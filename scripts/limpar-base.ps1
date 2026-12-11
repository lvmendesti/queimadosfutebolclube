param(
    [ValidateSet('local', 'prod')]
    [string]$Db = 'local',
    [string]$Confirmacao,
    [string]$BackupDir = (Join-Path $PSScriptRoot 'backups')
)

$ErrorActionPreference = 'Stop'
$Root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$EnvFile = Join-Path $Root '.env.prod.local'

function Import-DotEnv([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) { throw "Arquivo de ambiente não encontrado: $Path" }
    foreach ($line in Get-Content -LiteralPath $Path) {
        $text = $line.Trim(); if ([string]::IsNullOrWhiteSpace($text) -or $text.StartsWith('#')) { continue }
        $parts = $text -split '=', 2; if ($parts.Count -ne 2) { continue }
        $value = $parts[1].Trim(); if (($value.StartsWith('"') -and $value.EndsWith('"')) -or ($value.StartsWith("'") -and $value.EndsWith("'"))) { $value = $value.Substring(1, $value.Length - 2) }
        [Environment]::SetEnvironmentVariable($parts[0].Trim(), $value, 'Process')
    }
}

if ($Db -eq 'prod') { Import-DotEnv $EnvFile }
else {
    $env:POSTGRES_SUPERUSER = 'postgres'; $env:POSTGRES_SUPERPASSWORD = 'postgres_local_dev'
    $env:QFC_ADMIN_DB_PASSWORD = 'admin_local_dev'; $env:QFC_SOCIOS_DB_PASSWORD = 'socios_local_dev'; $env:QFC_AUDITORIA_DB_PASSWORD = 'auditoria_local_dev'; $env:QFC_CONTEUDO_DB_PASSWORD = 'conteudo_local_dev'
    $env:QFC_DB_ADMIN_CONNECTION = 'Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres_local_dev;Ssl Mode=Disable'
    $env:QFC_SOCIOS_CONNECTION = 'Host=localhost;Port=5432;Database=qfc_socios;Username=app_socios;Password=socios_local_dev;Ssl Mode=Disable'
    $env:QFC_AUDITORIA_CONNECTION = 'Host=localhost;Port=5432;Database=qfc_auditoria;Username=app_auditoria;Password=auditoria_local_dev;Ssl Mode=Disable'
}

$adminConnection = $env:QFC_DB_ADMIN_CONNECTION
if ([string]::IsNullOrWhiteSpace($adminConnection)) { throw 'QFC_DB_ADMIN_CONNECTION não foi definido.' }
$Confirmacao = if ($Confirmacao) { $Confirmacao } else { Read-Host 'Digite LIMPAR para continuar' }
if ($Confirmacao -cne 'LIMPAR') { throw 'Operação cancelada. A confirmação exata LIMPAR é obrigatória.' }

New-Item -ItemType Directory -Force -Path $BackupDir | Out-Null
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$sociosBackup = Join-Path $BackupDir "qfc_socios-$stamp.dump"
$auditoriaBackup = Join-Path $BackupDir "qfc_auditoria-$stamp.dump"

if ($Db -eq 'local') {
    $compose = @('-p', 'qfc-local', '-f', (Join-Path $Root 'infra/vps/docker-compose.yml'), '-f', (Join-Path $Root 'infra/vps/docker-compose.local.yml'))
    docker compose @compose --profile apis up -d postgres | Out-Null
    $container = (docker compose @compose ps -q postgres).Trim()
    if ([string]::IsNullOrWhiteSpace($container)) { throw 'Container local do Postgres não foi encontrado.' }
    Get-Content -Raw (Join-Path $Root 'infra/postgres/local-bootstrap.sql') | docker exec -i $container psql -v ON_ERROR_STOP=1 -U postgres -d postgres
    if ($LASTEXITCODE -ne 0) { throw 'Bootstrap local falhou.' }
    Get-Content -Raw (Join-Path $Root 'infra/postgres/migracoes/admin.sql') | docker exec -i $container psql -v ON_ERROR_STOP=1 -U postgres -d postgres -v admin_password=admin_local_dev
    if ($LASTEXITCODE -ne 0) { throw 'Migração admin falhou.' }
    Get-Content -Raw (Join-Path $Root 'infra/postgres/migracoes/auditoria.sql') | docker exec -i $container psql -v ON_ERROR_STOP=1 -U postgres -d qfc_auditoria
    if ($LASTEXITCODE -ne 0) { throw 'Migração auditoria falhou.' }
    Get-Content -Raw (Join-Path $Root 'infra/postgres/migracoes/socios.sql') | docker exec -i $container psql -v ON_ERROR_STOP=1 -U postgres -d qfc_socios
    if ($LASTEXITCODE -ne 0) { throw 'Migração sócios falhou.' }
    Write-Host "Criando backup local: $sociosBackup" -ForegroundColor Yellow
    docker exec $container sh -c 'pg_dump --format=custom --file=/tmp/qfc_socios.dump -U postgres -d qfc_socios'
    if ($LASTEXITCODE -ne 0) { throw 'Backup local de sócios falhou.' }
    docker cp "$container`:/tmp/qfc_socios.dump" $sociosBackup
    Write-Host "Criando backup local: $auditoriaBackup" -ForegroundColor Yellow
    docker exec $container sh -c 'pg_dump --format=custom --file=/tmp/qfc_auditoria.dump -U postgres -d qfc_auditoria'
    if ($LASTEXITCODE -ne 0) { throw 'Backup local de auditoria falhou.' }
    docker cp "$container`:/tmp/qfc_auditoria.dump" $auditoriaBackup
    Write-Host 'Limpando qfc_socios e qfc_auditoria em transações separadas...' -ForegroundColor Yellow
    Get-Content -Raw (Join-Path $PSScriptRoot 'limpar-base-pre-lancamento.sql') | docker exec -i $container psql -v ON_ERROR_STOP=1 -U postgres -d postgres
} else {
    Write-Host "Criando backup: $sociosBackup" -ForegroundColor Yellow
    pg_dump --format=custom --file $sociosBackup --dbname $env:QFC_SOCIOS_CONNECTION
    Write-Host "Criando backup: $auditoriaBackup" -ForegroundColor Yellow
    pg_dump --format=custom --file $auditoriaBackup --dbname $env:QFC_AUDITORIA_CONNECTION
    Write-Host 'Limpando qfc_socios e qfc_auditoria em transações separadas...' -ForegroundColor Yellow
    psql --dbname $adminConnection --file (Join-Path $PSScriptRoot 'limpar-base-pre-lancamento.sql')
}
if ($LASTEXITCODE -ne 0) { throw 'A limpeza falhou; restaure os backups antes de tentar novamente.' }
Write-Host 'Limpeza concluída. Usuários administrativos e tabelas de domínio não foram alterados.' -ForegroundColor Green
