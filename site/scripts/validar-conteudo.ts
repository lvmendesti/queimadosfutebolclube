import Ajv2020 from 'ajv/dist/2020.js'
import addFormats from 'ajv-formats'
import { readFile } from 'node:fs/promises'
import { resolve } from 'node:path'

const root = resolve(process.cwd(), '..')
const ajv = new Ajv2020({ allErrors: true, strict: false })
addFormats(ajv)
const files = [
  ['clube.json', 'clube.schema.json'], ['historia.json', 'historia.schema.json'],
  ['jogos.json', 'jogos.schema.json'], ['elenco/elenco.json', 'elenco.schema.json'],
] as const
for (const [dataFile, schemaFile] of files) {
  const data = JSON.parse(await readFile(resolve(root, 'content', dataFile), 'utf8'))
  const schema = JSON.parse(await readFile(resolve(root, 'content/schemas', schemaFile), 'utf8'))
  if (!ajv.compile(schema)(data)) throw new Error(`${dataFile}: ${JSON.stringify(ajv.errors)}`)
  console.log(`OK ${dataFile}`)
}
console.log('Conteúdo JSON válido.')
