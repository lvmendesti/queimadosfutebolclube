# Guia de design — site do Queimados Futebol Clube

## Ideia central
Um site alvinegro, forte e orgulhoso, que faça o torcedor sentir mais de 100 anos de história
em poucos segundos. O escudo é o protagonista; a história é o argumento; o sócio-torcedor é o convite.

Palavras-guia: **tradição, orgulho da Baixada, raça, comunidade.**

## Cores
| Uso | Cor |
| --- | --- |
| Fundo principal das seções de impacto | Preto `#0A0A0A` |
| Fundo das seções de leitura | Branco `#FFFFFF` e branco gelo `#F4F4F2` |
| Texto sobre preto | Branco `#FFFFFF` |
| Texto sobre branco | Preto `#0A0A0A` |
| Textos secundários e linhas | Cinzas `#6B6B6B`, `#BDBDBD`, `#2A2A2A` |
| Destaque | Nenhuma cor extra. Destaque se faz com contraste invertido (bloco branco sobre preto e vice-versa), tamanho e peso da fonte |

- Alternar seções pretas e brancas para dar ritmo à rolagem.
- Contraste mínimo WCAG AA em tudo; foco do teclado visível (contorno branco em fundo preto, preto em fundo branco).
- Se o escudo oficial tiver outra cor (ex.: um detalhe), usar essa cor só no próprio escudo.

## Tipografia (Google Fonts, auto-hospedadas)
- Títulos: fonte condensada e forte, estilo esportivo (ex.: **Bebas Neue** ou **Oswald**), em caixa alta.
- Texto: fonte de leitura limpa (ex.: **Inter** ou **Source Sans 3**), 16–18 px no celular.
- Números grandes (1922, placares, anos de títulos) na fonte de título, em tamanho de destaque.

## O escudo
- Arquivo oficial em SVG (preferido) ou PNG transparente ≥ 1200 px, enviado pelo clube. Até chegar, usar um marcador neutro com o texto "ESCUDO" e nunca desenhar um escudo inventado.
- Na página inicial, o escudo aparece grande no topo, centralizado no celular e à esquerda ou centro no computador, sobre fundo preto com textura sutil (grão ou linhas finas).
- Animação de entrada discreta (leve aparecer e subir), desligada quando o usuário prefere menos movimento (`prefers-reduced-motion`).
- Versão pequena no cabeçalho fixo, versão marca-d'água (opacidade baixa) em seções pretas.
- Página própria "Escudo, cores e hino": escudo grande, significado dos elementos (texto da diretoria), evolução do escudo se houver imagens antigas (há registro do primeiro escudo e uniforme em foto de 1922 da revista O Malho; pedir ao clube).

## A história
- Selo recorrente: **"DESDE 1922"** e **"DRAGÃO DA BAIXADA"** (apelido público, confirmar uso oficial).
- Contador grande na página inicial: "**104 anos** de história" (calcular a partir de 26/03/1922, atualizar sozinho a cada ano).
- Página História com **linha do tempo vertical** (celular) que vira horizontal ou em duas colunas no computador, com os marcos de `content/historia.json` e fotos antigas quando houver.
- Títulos como **galeria de troféus**: cartões pretos com o ano em número grande e o nome do título.

## Página inicial, de cima para baixo
1. **Abertura (preto):** escudo grande, "QUEIMADOS FUTEBOL CLUBE", "Dragão da Baixada · Desde 1922", botões "Seja sócio" (branco sólido) e "Próximo jogo" (contorno).
2. **Faixa de jogo (branco):** próximo jogo com contagem regressiva e último resultado com placar grande.
3. **Nossa história (preto):** contador de anos, 3 marcos da linha do tempo e link "Conheça a história".
4. **Notícias (branco):** 3 a 6 cartões com foto, vindos do Instagram e das notícias do site.
5. **Títulos (preto):** carrossel ou grade dos troféus.
6. **Galeria (branco):** mosaico de fotos dos jogos e da torcida.
7. **Seja sócio (preto, chamada forte):** frase curta, 3 benefícios, botão.
8. **Patrocinadores (branco):** logos em escala de cinza, coloridos ao passar o mouse.
9. **Rodapé (preto):** escudo pequeno, endereço, redes sociais, links, CNPJ, privacidade.

## Celular e computador
- Projetar primeiro para 360 px de largura; testar em 360, 390, 768, 1024, 1280 e 1440 px.
- Celular: menu em gaveta com botão grande; botões com no mínimo 44 px de altura; nada de texto em cima de foto sem faixa escura por baixo.
- Computador: largura máxima de conteúdo 1200 px; cabeçalho fixo que encolhe ao rolar; grades de 3 a 4 colunas.
- Imagens responsivas (`srcset`), WebP/AVIF, carregamento preguiçoso abaixo da dobra.
- Meta: Lighthouse ≥ 90 em desempenho, acessibilidade, boas práticas e SEO, no celular.

## Visibilidade (ser encontrado)
- Título e descrição por página; Open Graph com imagem do escudo para quando o link for compartilhado no WhatsApp e redes.
- Dados estruturados `SportsTeam` e `SportsEvent` (jogos).
- sitemap.xml, robots.txt, URLs em português e sem acento (/historia, /noticias/slug).
- Link para o Instagram oficial em destaque no cabeçalho e no rodapé.
- Favicon e ícone de app (escudo) para quem salvar o site na tela do celular.

## Proibido
- Inventar escudo, títulos, fatos ou depoimentos.
- Usar escudos, logos ou fotos de outros clubes e de terceiros.
- Cores fora do preto, branco e cinzas (exceto patrocinadores e o próprio escudo).
- Carrossel automático rápido, vídeos com som automático, pop-ups ao abrir.
