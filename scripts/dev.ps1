param(
    [ValidateSet('prod', 'local')]
    [string]$Db = 'prod'
)

$ErrorActionPreference = 'Stop'
$Root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$ApiProject = Join-Path $Root 'api/src/Qfc.Admin.Api'
$AssociadosApiProject = Join-Path $Root 'api/src/Qfc.Associados.Api'
$Compose = @('-p', 'qfc-local', '-f', (Join-Path $Root 'infra/vps/docker-compose.yml'), '-f', (Join-Path $Root 'infra/vps/docker-compose.local.yml'))

function Import-DotEnv([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path)) { throw "Arquivo de ambiente não encontrado: $Path" }
    foreach ($line in Get-Content -LiteralPath $Path) {
        $text = $line.Trim()
        if ([string]::IsNullOrWhiteSpace($text) -or $text.StartsWith('#')) { continue }
        $parts = $text -split '=', 2
        if ($parts.Count -ne 2) { continue }
        $name = $parts[0].Trim()
        $value = $parts[1].Trim()
        if (($value.StartsWith('"') -and $value.EndsWith('"')) -or ($value.StartsWith("'") -and $value.EndsWith("'"))) { $value = $value.Substring(1, $value.Length - 2) }
        [Environment]::SetEnvironmentVariable($name, $value, 'Process')
    }
}

function Add-SslRequire([string]$Name) {
    $value = [Environment]::GetEnvironmentVariable($Name, 'Process')
    if ([string]::IsNullOrWhiteSpace($value)) { throw "$Name não foi definido." }
    if ($value -notmatch '(?i)ssl\s*mode\s*=') { [Environment]::SetEnvironmentVariable($Name, "$value;Ssl Mode=Require", 'Process') }
}

if ($Db -eq 'prod') {
    Import-DotEnv (Join-Path $Root '.env.prod.local')
    Add-SslRequire 'QFC_ADMIN_CONNECTION'; Add-SslRequire 'QFC_SOCIOS_CONNECTION'; Add-SslRequire 'QFC_AUDITORIA_CONNECTION'; Add-SslRequire 'QFC_ASSOCIADOS_CONNECTION'
} else {
    $env:POSTGRES_SUPERUSER = 'postgres'; $env:POSTGRES_SUPERPASSWORD = 'postgres_local_dev'
    $env:QFC_ADMIN_DB_PASSWORD = 'admin_local_dev'; $env:QFC_SOCIOS_DB_PASSWORD = 'socios_local_dev'; $env:QFC_AUDITORIA_DB_PASSWORD = 'auditoria_local_dev'; $env:QFC_CONTEUDO_DB_PASSWORD = 'conteudo_local_dev'; $env:QFC_FINANCEIRO_DB_PASSWORD = 'financeiro_local_dev'; $env:QFC_ASSOCIADOS_DB_PASSWORD = 'associados_local_dev'
    if ([string]::IsNullOrWhiteSpace($env:QFC_FIELD_ENCRYPTION_KEY)) { $env:QFC_FIELD_ENCRYPTION_KEY = 'AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=' }
    if ([string]::IsNullOrWhiteSpace($env:QFC_FIELD_HMAC_KEY)) { $env:QFC_FIELD_HMAC_KEY = 'BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB=' }
    $env:QFC_ADMIN_CONNECTION = 'Host=localhost;Port=5432;Database=qfc_admin;Username=app_admin;Password=admin_local_dev;Ssl Mode=Disable'
    $env:QFC_SOCIOS_CONNECTION = 'Host=localhost;Port=5432;Database=qfc_socios;Username=app_socios;Password=socios_local_dev;Ssl Mode=Disable'
    $env:QFC_AUDITORIA_CONNECTION = 'Host=localhost;Port=5432;Database=qfc_auditoria;Username=app_auditoria;Password=auditoria_local_dev;Ssl Mode=Disable'
    $env:QFC_ADMIN_ORIGIN = 'http://localhost:5173'
    $env:QFC_ASSOCIADOS_CONNECTION = 'Host=localhost;Port=5432;Database=qfc_associados;Username=app_associados;Password=associados_local_dev;Ssl Mode=Disable'
    $env:QFC_ASSOCIADOS_API_URL = 'http://localhost:5090'
    $env:QFC_SERVICE_CLIENT_ID = 'qfc-recadastros'
    $env:QFC_SERVICE_CLIENT_SECRET = 'local-service-secret'
    $env:QFC_SERVICE_AUTH_SIGNING_KEY = 'local-service-signing-key'
    docker compose @Compose --profile apis up -d postgres
    for ($i = 0; $i -lt 20; $i++) {
        docker compose @Compose exec -T postgres pg_isready -U postgres -d postgres | Out-Null
        if ($LASTEXITCODE -eq 0) { break }
        Start-Sleep -Seconds 2
    }
    if ($LASTEXITCODE -ne 0) { throw 'Postgres local não ficou pronto.' }
    Get-Content -Raw (Join-Path $Root 'infra/postgres/local-bootstrap.sql') | docker compose @Compose exec -T postgres psql -v ON_ERROR_STOP=1 -U postgres -d postgres
    if ($LASTEXITCODE -ne 0) { throw 'Bootstrap local falhou.' }
    docker compose @Compose exec -T postgres sh -c 'psql -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d qfc_auditoria -f /migracoes/auditoria.sql'
    if ($LASTEXITCODE -ne 0) { throw 'Migração auditoria falhou.' }
    docker compose @Compose exec -T postgres sh -c 'psql -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d postgres -v admin_password="$QFC_ADMIN_DB_PASSWORD" -f /migracoes/admin.sql'
    if ($LASTEXITCODE -ne 0) { throw 'Migração admin falhou.' }
    docker compose @Compose exec -T postgres sh -c 'psql -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d qfc_socios -f /migracoes/socios.sql'
    if ($LASTEXITCODE -ne 0) { throw 'Migração sócios falhou.' }
    docker compose @Compose exec -T postgres sh -c 'psql -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d postgres -v associados_password="$QFC_ASSOCIADOS_DB_PASSWORD" -f /migracoes/associados.sql'
    if ($LASTEXITCODE -ne 0) { throw 'Migração associados falhou.' }
}

$env:ASPNETCORE_ENVIRONMENT = 'LocalProd'
$env:QFC_EXTERNAL_MESSAGES_ENABLED = 'false'
$env:QFC_EMAIL_MODE = 'console'
$env:QFC_DEV_AUTH_NO_EMAIL = 'true'
$env:QFC_WHATSAPP_ENABLED = 'false'
$env:QFC_ADMIN_ORIGIN = 'http://localhost:5173'
$env:QFC_APPLY_MIGRATIONS = 'false'
$env:QFC_ADMIN_API_TARGET = 'http://localhost:5008'
$env:VITE_ADMIN_READ_ONLY = 'false'
$env:QFC_DATA_PROTECTION_KEYS_PATH = Join-Path $Root '.data/admin-keys-local'
New-Item -ItemType Directory -Force -Path $env:QFC_DATA_PROTECTION_KEYS_PATH | Out-Null
$logDir = Join-Path $Root '.data/admin-local'
New-Item -ItemType Directory -Force -Path $logDir | Out-Null

$api = $null; $associadosApi = $null; $admin = $null
try {
    $api = Start-Process -FilePath 'dotnet' -ArgumentList @('watch', 'run', '--project', $ApiProject, '--no-launch-profile', '--urls', 'http://localhost:5008') -WorkingDirectory $Root -RedirectStandardOutput (Join-Path $logDir 'api.stdout.log') -RedirectStandardError (Join-Path $logDir 'api.stderr.log') -PassThru
    $associadosApi = Start-Process -FilePath 'dotnet' -ArgumentList @('watch', 'run', '--project', $AssociadosApiProject, '--no-launch-profile', '--urls', 'http://localhost:5090') -WorkingDirectory $Root -RedirectStandardOutput (Join-Path $logDir 'associados.stdout.log') -RedirectStandardError (Join-Path $logDir 'associados.stderr.log') -PassThru
    $admin = Start-Process -FilePath 'npm.cmd' -ArgumentList @('run', 'dev', '--workspace', '@qfc/web-admin') -WorkingDirectory $Root -RedirectStandardOutput (Join-Path $logDir 'admin.stdout.log') -RedirectStandardError (Join-Path $logDir 'admin.stderr.log') -PassThru
    Write-Host 'API recadastramento: http://localhost:5008 | API associados: http://localhost:5090 | Admin: http://localhost:5173' -ForegroundColor Cyan
    Write-Host 'Modo LocalProd ativo. Mensagens externas desabilitadas.' -ForegroundColor Yellow
    while (-not $api.HasExited -and -not $associadosApi.HasExited -and -not $admin.HasExited) { Start-Sleep -Seconds 1 }
} finally {
    foreach ($process in @($api, $associadosApi, $admin)) {
        if ($null -ne $process -and -not $process.HasExited) { taskkill.exe /PID $process.Id /T /F | Out-Null }
    }
}
