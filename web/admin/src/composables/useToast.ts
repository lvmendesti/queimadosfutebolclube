import { ref } from 'vue'
const mensagem = ref(''); const tipo = ref<'sucesso' | 'erro'>('sucesso'); let timer: number | undefined
export function useToast() { return { mensagem, tipo, mostrar(texto: string, variante: 'sucesso' | 'erro' = 'sucesso') { mensagem.value = texto; tipo.value = variante; if (timer) clearTimeout(timer); timer = window.setTimeout(() => mensagem.value = '', 3500) } } }
