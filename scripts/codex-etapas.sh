#!/usr/bin/env bash
# Roda as etapas do projeto Queimados FC no Codex CLI, uma por vez, com revisão entre elas.
#
# Uso:
#   ./scripts/codex-etapas.sh init              prepara o repositório Git (uma vez)
#   ./scripts/codex-etapas.sh 00                estrutura do código
#   ./scripts/codex-etapas.sh 01                conteúdo do Instagram e dados públicos
#   ./scripts/codex-etapas.sh 02                site com o layout
#   ./scripts/codex-etapas.sh 03                arquivos de publicação (não publica nada)
#   ./scripts/codex-etapas.sh 04 base           base segura do sistema
#   ./scripts/codex-etapas.sh 04 "Planos"       um módulo da fase 2
#   ./scripts/codex-etapas.sh 05 "Financeiro"   um módulo da fase 3
#   ./scripts/codex-etapas.sh status            mostra etapas já feitas
#
# Cada etapa: cria uma branch, roda o Codex com o prompt de prompts/, roda build e testes,
# faz commit e para para você revisar. Nada é enviado ao GitHub nem à Hostinger sozinho.
#
# Requisitos: git, node 20+, npm, .NET SDK 10, codex (CLI logado).
# Windows: use WSL ou Git Bash.

set -euo pipefail

RAIZ="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$RAIZ"
LOGS="$RAIZ/logs"
mkdir -p "$LOGS"

# Rede liberada dentro do sandbox para npm e NuGet instalarem pacotes.
# Para rodar sem rede, exporte CODEX_REDE=false antes do script.
CODEX_REDE="${CODEX_REDE:-true}"

azul()  { printf '\033[1;34m%s\033[0m\n' "$*"; }
verde() { printf '\033[1;32m%s\033[0m\n' "$*"; }
erro()  { printf '\033[1;31mERRO: %s\033[0m\n' "$*" >&2; exit 1; }
aviso() { printf '\033[1;33m%s\033[0m\n' "$*"; }

checar_requisitos() {
  local faltando=()
  for cmd in git node npm dotnet codex; do
    command -v "$cmd" >/dev/null 2>&1 || faltando+=("$cmd")
  done
  if ((${#faltando[@]})); then
    erro "instale antes de continuar: ${faltando[*]}"
  fi
  local node_maior
  node_maior="$(node -p 'process.versions.node.split(".")[0]')"
  ((node_maior >= 20)) || erro "Node 20 ou mais novo é necessário (atual: $(node -v))"
  dotnet --list-sdks | grep -q '^10\.' \
    || erro ".NET SDK 10 é necessário (instalados: $(dotnet --list-sdks | cut -d' ' -f1 | tr '\n' ' '))"
}

arvore_limpa() {
  [[ -z "$(git status --porcelain)" ]] \
    || erro "há alterações sem commit. Faça commit ou descarte antes de rodar outra etapa."
}

# Extrai o N-ésimo bloco ``` ... ``` de um arquivo Markdown (N começa em 1).
extrair_bloco() {
  local arquivo="$1" n="$2"
  awk -v alvo="$n" '
    /^```/ { if (dentro) { dentro=0; if (++conta==alvo) exit; next } else { dentro=1; next } }
    dentro && conta==alvo-1 { print }
  ' "$arquivo"
}

rodar_codex() {
  local etapa="$1" prompt="$2"
  local saida="$LOGS/etapa-$etapa-$(date +%Y%m%d-%H%M).md"
  azul "Rodando o Codex na etapa $etapa (pode levar vários minutos)..."
  codex exec \
    --sandbox workspace-write \
    -c "sandbox_workspace_write.network_access=$CODEX_REDE" \
    -o "$saida" \
    "$prompt"
  verde "Resposta final do Codex salva em: ${saida#$RAIZ/}"
}

verificar() {
  local ok=true verificou=false
  if [[ -f package.json ]]; then
    azul "Instalando dependências do workspace npm..."
    npm ci --no-audit --no-fund || npm install --no-audit --no-fund || ok=false
  fi
  if [[ -f site/package.json ]]; then
    verificou=true
    azul "Verificando o site (Nuxt)..."
    (cd site && npm run check && npm run generate) || ok=false
  fi
  for app in web/socio web/admin; do
    if [[ -f "$app/package.json" ]]; then
      verificou=true
      azul "Verificando $app (Vue)..."
      (cd "$app" && npm run build && npm run test -- --run) || ok=false
    fi
  done
  if [[ -f api/Qfc.sln ]]; then
    verificou=true
    azul "Verificando a API (.NET)..."
    (cd api && dotnet build --nologo -warnaserror && dotnet test --nologo --no-build) || ok=false
  fi
  if [[ "$verificou" == false ]]; then
    aviso "Ainda não há site/, web/ nem api/ para verificar."
  elif [[ "$ok" == true ]]; then
    verde "Build e testes passaram."
  else
    aviso "Algo falhou. Revise antes de seguir; você pode pedir ao Codex: codex exec resume --last \"corrija os erros do build e dos testes\""
  fi
}

etapa() {
  local num="$1" modulo="${2:-}"
  local arquivo prompt branch
  arquivo="$(ls prompts/"$num"-*.md 2>/dev/null | head -n1)" || true
  [[ -n "$arquivo" ]] || erro "não achei prompts/$num-*.md"

  case "$num" in
    01)
      [[ -n "$(ls import/instagram/*.zip 2>/dev/null)" ]] \
        || aviso "Sem exportação em import/instagram/. O Codex vai trabalhar só com dados públicos."
      [[ -n "$(ls import/marca/* 2>/dev/null)" ]] \
        || aviso "Sem escudo em import/marca/. O site usará o marcador até o arquivo chegar."
      prompt="$(extrair_bloco "$arquivo" 1)"
      ;;
    04)
      [[ -n "$modulo" ]] || erro "informe 'base' ou o nome do módulo. Ex.: $0 04 base"
      if [[ "$modulo" == "base" ]]; then
        prompt="$(extrair_bloco "$arquivo" 1)"
      else
        prompt="$(extrair_bloco "$arquivo" 2 | sed "s/<NOME>/$modulo/g")"
      fi
      ;;
    05)
      [[ -n "$modulo" ]] || erro "informe o nome do módulo. Ex.: $0 05 \"Financeiro\""
      prompt="$(extrair_bloco "$arquivo" 1 | sed "s/<NOME>/$modulo/g")"
      ;;
    *)
      prompt="$(extrair_bloco "$arquivo" 1)"
      ;;
  esac
  [[ -n "$prompt" ]] || erro "não consegui ler o prompt de $arquivo"

  checar_requisitos
  arvore_limpa

  branch="etapa-$num${modulo:+-$(echo "$modulo" | tr '[:upper:] ' '[:lower:]-' | tr -cd 'a-z0-9-')}"
  git switch -c "$branch" 2>/dev/null || git switch "$branch"

  rodar_codex "$num" "$prompt"
  verificar

  git add -A
  if git diff --cached --quiet; then
    aviso "O Codex não alterou nenhum arquivo."
  else
    git commit -q -m "Etapa $num${modulo:+ ($modulo)}: $(basename "$arquivo" .md)"
    verde "Commit feito na branch $branch."
  fi

  cat <<EOF

Próximos passos:
  1. Revise o que mudou:      git diff main...$branch --stat
  2. Leia a resposta do Codex na pasta logs/
  3. Peça ajustes, se precisar: codex exec resume --last "seu pedido"
  4. Aprovado? junte na main:  git switch main && git merge --no-ff $branch
EOF
}

iniciar() {
  checar_requisitos
  if [[ ! -d .git ]]; then
    git init -q -b main
    git add -A
    git commit -q -m "Pacote inicial do projeto Queimados FC"
    verde "Repositório Git criado na branch main."
  else
    aviso "Repositório Git já existe."
  fi
  mkdir -p import/instagram import/marca import/historia
  cat <<EOF

Pronto. Agora:
  - Coloque a exportação do Instagram em import/instagram/ e o escudo em import/marca/
  - (Opcional) crie o repositório privado no GitHub e faça o push:
      gh repo create queimados-fc --private --source=. --push
  - Rode a primeira etapa: ./scripts/codex-etapas.sh 00
EOF
}

status() {
  azul "Etapas registradas no Git:"
  git log --oneline --all --grep='^Etapa' || true
}

case "${1:-}" in
  init)   iniciar ;;
  status) status ;;
  0[0-5]) etapa "$1" "${2:-}" ;;
  *)      sed -n '2,17p' "$0" ;;
esac
