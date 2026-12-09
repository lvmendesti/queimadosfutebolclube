import Ajv2020 from 'ajv/dist/2020.js'
import addFormats from 'ajv-formats'
import { readFile, readdir } from 'node:fs/promises'
import { resolve } from 'node:path'

const root = resolve(process.cwd(), '..')
const ajv = new Ajv2020({ allErrors: true, strict: false })
addFormats(ajv)
const files = [
  ['clube.json', 'clube.schema.json'], ['historia.json', 'historia.schema.json'],
  ['jogos.json', 'jogos.schema.json'], ['elenco/elenco.json', 'elenco.schema.json'],
  ['socio-torcedor.json', 'socio-torcedor.schema.json'],
] as const
for (const [dataFile, schemaFile] of files) {
  const data = JSON.parse(await readFile(resolve(root, 'content', dataFile), 'utf8'))
  const schema = JSON.parse(await readFile(resolve(root, 'content/schemas', schemaFile), 'utf8'))
  const validate = ajv.compile(schema)
  if (!validate(data)) throw new Error(`${dataFile}: ${JSON.stringify(ajv.errors)}`)
  console.log(`OK ${dataFile}`)
}

const validateNoticia = ajv.compile(JSON.parse(await readFile(resolve(root, 'content/schemas/noticia.schema.json'), 'utf8')))
for (const file of await readdir(resolve(root, 'content/noticias'))) {
  if (!file.endsWith('.md')) continue
  const source = await readFile(resolve(root, 'content/noticias', file), 'utf8')
  if (!source.startsWith('---')) throw new Error(`noticias/${file}: frontmatter ausente`)
  const end = source.indexOf('\n---', 3)
  if (end < 0) throw new Error(`noticias/${file}: frontmatter não encerrado`)
  const frontmatter: Record<string, unknown> = {}
  for (const line of source.slice(3, end).split(/\r?\n/)) {
    const match = line.match(/^([\w_]+):\s*(.*)$/)
    if (!match) continue
    const key = match[1]!
    const raw = match[2]!
    const value = raw.trim().replace(/\s+#.*$/, '')
    frontmatter[key] = value === 'null' ? null : value === 'true' ? true : value === 'false' ? false : value.replace(/^['"]|['"]$/g, '')
  }
  if (!validateNoticia(frontmatter)) throw new Error(`noticias/${file}: ${JSON.stringify(ajv.errors)}`)
  console.log(`OK noticias/${file}`)
}
console.log('Conteúdo JSON e frontmatter Markdown válidos.')
