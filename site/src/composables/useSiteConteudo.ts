import clube from '../../../content/clube.json'
import historia from '../../../content/historia.json'
import jogos from '../../../content/jogos.json'
import elenco from '../../../content/elenco/elenco.json'
import socio from '../../../content/socio-torcedor.json'

export type Jogo = (typeof jogos.jogos)[number]
export type Atleta = { slug: string; nome_esportivo: string; posicao: string; numero?: number | null; ativo?: boolean }
export type PlanoSocio = { nome: string; valor?: string; beneficios: string[] }
export type Noticia = { titulo: string; data: string; resumo: string; tema: string; capa?: string; capa_alt?: string; rascunho: boolean; corpo: string; slug: string }

const elencoConteudo = elenco as unknown as { temporada: number; atletas: Atleta[]; comissao_tecnica: Array<Record<string, unknown>> }
const socioConteudo = socio as unknown as { planos: PlanoSocio[]; beneficios: Array<Record<string, unknown>>; perguntas_frequentes: Array<Record<string, unknown>>; adesao: { disponivel: boolean; observacao: string } }

const rawNoticias = import.meta.glob('../../../content/noticias/*.md', { query: '?raw', import: 'default', eager: true }) as Record<string, string>
const parseNoticia = (raw: string, path: string): Noticia | null => {
  const end = raw.indexOf('\n---', 3)
  if (end < 0) return null
  const meta: Record<string, string | boolean | null> = {}
  for (const line of raw.slice(3, end).split(/\r?\n/)) {
    const m = line.match(/^([\w_]+):\s*(.*)$/)
    if (!m) continue
    let value: string | boolean | null = m[2]!.replace(/\s+#.*$/, '').trim().replace(/^['"]|['"]$/g, '')
    if (value === 'true') value = true
    if (value === 'false') value = false
    if (value === 'null') value = null
    meta[m[1]!] = value
  }
  const slug = path.split('/').pop()!.replace(/\.md$/, '')
  return { ...meta, corpo: raw.slice(end + 4).trim(), slug } as Noticia
}

const noticias = Object.entries(rawNoticias).map(([path, raw]) => parseNoticia(raw, path)).filter((item): item is Noticia => Boolean(item && !item.rascunho))

export const useSiteConteudo = () => ({ clube, historia, jogos, elenco: elencoConteudo, socio: socioConteudo, noticias })
export const confirmado = <T extends { confirmar?: boolean }>(item: T | undefined | null): item is T => Boolean(item && item.confirmar !== true)
export const idadeClube = () => { const fundacao = new Date('1922-03-26T00:00:00-03:00'); const hoje = new Date(); return hoje.getFullYear() - fundacao.getFullYear() - (hoje < new Date(hoje.getFullYear(), 2, 26) ? 1 : 0) }
export const formatarData = (date: string) => new Intl.DateTimeFormat('pt-BR', { dateStyle: 'long' }).format(new Date(`${date}T12:00:00`))
