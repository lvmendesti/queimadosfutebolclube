# Requisitos — Queimados Futebol Clube

## Objetivo
Dar ao clube presença oficial na internet e um sistema para sócio-torcedor, cobrança e contas,
em três fases. Endereço: https://queimadosfutebolclube.com.br

## Fase 1 — Site institucional (estático)

### Mapa do site
- **Início:** próximo jogo, último resultado, notícias recentes, botão "Seja sócio", patrocinadores.
- **O Clube:** História, Títulos, Escudo/cores/hino, Diretoria e conselho, Estádio e como chegar, Transparência (estatuto e balancetes).
- **Futebol:** Elenco profissional, Comissão técnica, Categorias de base, Jogos e resultados, Tabela do campeonato.
- **Notícias:** lista, página da notícia, busca por tema.
- **Galeria:** fotos por jogo, vídeos.
- **Sócio-torcedor:** planos e benefícios, como se associar, perguntas frequentes, botão "Quero ser sócio" (na fase 1 leva a formulário simples ou WhatsApp da secretaria).
- **Patrocínio:** nossos parceiros, cotas de patrocínio, contato comercial.
- **Contato:** WhatsApp e e-mail, endereço e mapa, imprensa, redes sociais.
- **Rodapé:** endereço, redes, CNPJ, política de privacidade.
- **Área do sócio:** link reservado, ativado na fase 2.

### Requisitos do site
- Conteúdo vem de `content/`; atualizar uma notícia ou resultado não exige mexer em código.
- Funciona bem no celular; carrega rápido em 4G.
- SEO básico: títulos, descrições, Open Graph, sitemap.xml, dados estruturados `SportsTeam`.
- Fase 1 sem formulários que enviem dados: contato e interesse em ser sócio por links de WhatsApp e e-mail. Formulários entram na fase 2 via API do sistema.
- Política de privacidade e aviso de cookies se houver analytics.

## Fase 2 — Sócio-torcedor e cobrança

1. **Adesão e planos:** planos com nome, valor e benefícios; adesão pelo celular; dependentes; aceite de termos; indicação de amigo.
2. **Área do sócio:** carteirinha digital com QR Code, impressão em papel (PDF) e pedido de cartão PVC; mensalidades pagas e em aberto; segunda via; atualizar dados; trocar plano ou cancelar; benefícios com parceiros.
3. **Carteirinha PVC:** pedido pelo sócio (taxa opcional), lista para a gráfica (nome, foto, número, plano), status pedido → em produção → entregue, segunda via com cancelamento da anterior.
4. **Mensalidades e cobrança:** Pix, boleto e cartão; cobrança recorrente; lembrete antes do vencimento e aviso de atraso; baixa automática via webhook; bloqueio de benefícios para inadimplente e reativação ao pagar; recibo.
5. **Secretaria:** ficha completa com foto e histórico; busca por nome, CPF ou número; cadastro no balcão; pagamento em dinheiro registrado; importação de planilha; aniversariantes.

## Fase 3 — Gestão administrativa

6. **Financeiro:** entradas (mensalidades, patrocínios, bilheteria, doações, cotas da federação) e saídas (salários, arbitragem, transporte, alimentação, aluguel de campo, material); contas a pagar com vencimento; saldo de caixa e banco; anexo de comprovante; centros de custo (profissional, base, sede).
7. **Prestação de contas:** balancete mensal para diretoria e conselho fiscal; sócios ativos, novos e cancelados; receita por plano e patrocinador; inadimplentes; exportar PDF/Excel.
8. **Comunicação:** mensagens por WhatsApp e e-mail por grupo; convites; pesquisas.
9. **Jogos e ingressos:** venda online com desconto para sócio; entrada pela carteirinha; controle de público.
10. **Futuro:** loja; cadastro de atletas e contratos; assembleias e votações online; doações.

## Perfis de acesso
Administrador, tesouraria (financeiro completo), secretaria (cadastro, sem valores), comunicação (só o site), sócio (só os próprios dados).

## Requisitos legais
- LGPD: base legal, consentimento, política de privacidade, encarregado de dados, consentimento do responsável para menores.
- Domínio e contas em nome do CNPJ do clube.

## Pendências da diretoria
CNPJ e forma jurídica; nº de sócios atuais; planos e valores; benefícios; quem opera; logo e fotos em alta; conta PJ; gateway de pagamento; orçamento; prazo.
