<script setup lang="ts">
/* Recadastramento de sócios — Queimados Futebol Clube
   Envia para a API .NET do serviço de sócios. */

useSeoMeta({
  title: 'Recadastramento de sócios | Queimados Futebol Clube',
  description: 'Sócio do Queimados, atualize seus dados e volte para o quadro social do Dragão da Baixada.',
  robots: 'noindex'
})

type Dependente = { nome: string; parentesco: string; dataNascimento: string }

const etapas = ['Seus dados', 'Seu título', 'Endereço', 'Dependentes']
const etapa = ref(0)
const enviando = ref(false)
const protocolo = ref('')
const emailStatus = ref<string | null>(null)
const erroGeral = ref('')
const idempotencyKey = ref('')
const erros = reactive<Record<string, string>>({})
const buscandoCep = ref(false)

const form = reactive({
  nome: '',
  dataNascimento: '',
  cpf: '',
  email: '',
  tituloNumero: '',
  naoSeiNumero: false,
  categoria: '',
  telefone: '',
  whatsapp: true,
  cep: '',
  logradouro: '',
  numero: '',
  complemento: '',
  bairro: '',
  cidade: 'Queimados',
  uf: 'RJ',
  dependentes: [] as Dependente[],
  consentimento: false,
  site: '' // honeypot (não preencher)
})

const categorias = ['Remido', 'Patrimonial', 'Contribuinte', 'Honorário', 'Outro']
const parentescos = ['Cônjuge', 'Filho(a)', 'Enteado(a)', 'Pai', 'Mãe', 'Outro']
const ufs = ['AC','AL','AP','AM','BA','CE','DF','ES','GO','MA','MT','MS','MG','PA','PB','PR','PE','PI','RJ','RN','RS','RO','RR','SC','SP','SE','TO']

/* ---------- máscaras ---------- */
const soDigitos = (v: string) => v.replace(/\D/g, '')
function formatarData(v: string) {
  const partes = v.split('-')
  return partes.length === 3 ? `${partes[2]}/${partes[1]}/${partes[0]}` : v || '—'
}
function mascaraCpf(v: string) {
  const d = soDigitos(v).slice(0, 11)
  return d.replace(/(\d{3})(\d)/, '$1.$2').replace(/(\d{3})(\d)/, '$1.$2').replace(/(\d{3})(\d{1,2})$/, '$1-$2')
}
function mascaraTelefone(v: string) {
  const d = soDigitos(v).slice(0, 11)
  if (d.length <= 2) return d.length ? `(${d}` : ''
  if (d.length <= 6) return `(${d.slice(0, 2)}) ${d.slice(2)}`
  if (d.length <= 10) return `(${d.slice(0, 2)}) ${d.slice(2, 6)}-${d.slice(6)}`
  return `(${d.slice(0, 2)}) ${d.slice(2, 7)}-${d.slice(7)}`
}
function mascaraCep(v: string) {
  const d = soDigitos(v).slice(0, 8)
  return d.length > 5 ? `${d.slice(0, 5)}-${d.slice(5)}` : d
}

watch(() => form.cpf, v => { form.cpf = mascaraCpf(v) })
watch(() => form.telefone, v => { form.telefone = mascaraTelefone(v) })
watch(() => form.cep, async v => {
  form.cep = mascaraCep(v)
  const d = soDigitos(v)
  if (d.length !== 8) return
  buscandoCep.value = true
  try {
    const r: any = await $fetch(`https://viacep.com.br/ws/${d}/json/`)
    if (!r.erro) {
      form.logradouro = r.logradouro || form.logradouro
      form.bairro = r.bairro || form.bairro
      form.cidade = r.localidade || form.cidade
      form.uf = r.uf || form.uf
      delete erros.cep
      nextTick(() => document.getElementById('numero')?.focus())
    }
  } catch { /* sem internet: usuário digita */ }
  finally { buscandoCep.value = false }
})

/* ---------- validação ---------- */
function cpfValido(v: string) {
  const c = soDigitos(v)
  if (c.length !== 11 || /^(\d)\1+$/.test(c)) return false
  const calc = (n: number) => {
    let s = 0
    for (let i = 0; i < n; i++) s += Number(c[i]) * (n + 1 - i)
    const r = (s * 10) % 11
    return r === 10 ? 0 : r
  }
  return calc(9) === Number(c[9]) && calc(10) === Number(c[10])
}

function validar(e: number) {
  Object.keys(erros).forEach(k => delete erros[k])
  if (e === 0) {
    if (form.nome.trim().split(/\s+/).length < 2) erros.nome = 'Digite seu nome completo.'
    if (!form.dataNascimento) erros.dataNascimento = 'Informe sua data de nascimento.'
    if (form.cpf && !cpfValido(form.cpf)) erros.cpf = 'CPF inválido. Confira os números ou deixe em branco.'
    if (form.email && !/^\S+@\S+\.\S+$/.test(form.email)) erros.email = 'E-mail inválido.'
  }
  if (e === 1) {
    if (!form.naoSeiNumero && !form.tituloNumero.trim()) erros.tituloNumero = 'Informe o número do título ou marque "Não sei o número".'
    if (!form.categoria) erros.categoria = 'Escolha a categoria do título.'
    const t = soDigitos(form.telefone).length
    if (t < 10 || t > 11) erros.telefone = 'Informe um telefone com DDD.'
  }
  if (e === 2) {
    if (soDigitos(form.cep).length !== 8) erros.cep = 'O CEP tem 8 números.'
    if (!form.logradouro.trim()) erros.logradouro = 'Informe a rua.'
    if (!form.numero.trim()) erros.numero = 'Informe o número (ou "s/n").'
    if (!form.bairro.trim()) erros.bairro = 'Informe o bairro.'
    if (!form.cidade.trim()) erros.cidade = 'Informe a cidade.'
    if (!form.uf) erros.uf = 'Escolha o estado.'
  }
  if (e === 3) {
    form.dependentes.forEach((d, i) => {
      if (!d.nome.trim()) erros[`dep${i}nome`] = 'Informe o nome do dependente.'
      if (!d.parentesco) erros[`dep${i}parentesco`] = 'Escolha o parentesco.'
      if (!d.dataNascimento) erros[`dep${i}dataNascimento`] = 'Informe a data de nascimento.'
    })
    if (!form.consentimento) erros.consentimento = 'Para enviar, é preciso autorizar o uso dos dados.'
  }
  const primeiro = Object.keys(erros)[0]
  if (primeiro) nextTick(() => document.getElementById(primeiro)?.focus())
  return !primeiro
}

function topo() {
  nextTick(() => document.getElementById('recadastro-topo')?.scrollIntoView({ behavior: 'smooth' }))
}
function avancar() { if (validar(etapa.value)) { etapa.value++; topo() } }
function voltar() { etapa.value--; topo() }

function addDependente() {
  if (form.dependentes.length < 6) form.dependentes.push({ nome: '', parentesco: '', dataNascimento: '' })
}
function removerDependente(i: number) { form.dependentes.splice(i, 1) }

/* ---------- envio ---------- */
async function enviar() {
  if (!validar(3)) return
  enviando.value = true
  erroGeral.value = ''
  const payload = {
    site: form.site,
    titular: {
      nome: form.nome.trim(),
      dataNascimento: form.dataNascimento,
      cpf: soDigitos(form.cpf) || null,
      titulo: { numero: form.naoSeiNumero ? '' : form.tituloNumero.trim(), naoSeiNumero: form.naoSeiNumero, categoria: form.categoria },
      telefone: soDigitos(form.telefone),
      whatsapp: form.whatsapp,
      email: form.email.trim() || null,
      endereco: {
        cep: soDigitos(form.cep), logradouro: form.logradouro.trim(), numero: form.numero.trim(),
        complemento: form.complemento.trim(), bairro: form.bairro.trim(), cidade: form.cidade.trim(), uf: form.uf
      }
    },
    dependentes: form.dependentes.map(d => ({ nome: d.nome.trim(), parentesco: d.parentesco, dataNascimento: d.dataNascimento })),
    consentimentoLGPD: form.consentimento
  }
  try {
    const config = useRuntimeConfig()
    const endpoint = `${config.public.socioApiBaseUrl || (import.meta.dev ? 'http://localhost:5143' : 'https://api.queimadosfutebolclube.com.br')}/v1/recadastramentos`
    if (!idempotencyKey.value) idempotencyKey.value = crypto.randomUUID()
    const r: any = await $fetch(endpoint, {
      method: 'POST',
      headers: { 'Idempotency-Key': idempotencyKey.value },
      body: payload
    })
    if (r?.protocolo) { protocolo.value = r.protocolo; emailStatus.value = r.emailStatus ?? null; idempotencyKey.value = ''; topo() }
    else erroGeral.value = 'Não foi possível enviar. Confira os dados e tente de novo.'
  } catch (e: any) {
    const status = e?.response?.status
    const body = e?.response?._data ?? e?.data
    if (status === 422 && body?.erros) Object.assign(erros, body.erros)
    erroGeral.value = status === 429
      ? 'Muitos envios em pouco tempo. Aguarde alguns minutos e tente de novo.'
      : status === 400
        ? 'A solicitação não pôde ser entendida. Confira os dados e tente novamente.'
        : status === 422
          ? 'Confira os campos destacados antes de enviar novamente.'
          : 'Não foi possível enviar agora. Verifique sua internet e tente de novo. Seus dados continuam preenchidos.'
  } finally {
    enviando.value = false
  }
}

const primeiroNome = computed(() => form.nome.trim().split(/\s+/)[0] || 'sócio')
const tituloResumo = computed(() => {
  const numero = form.naoSeiNumero ? 'Não sei o número' : form.tituloNumero.trim()
  const categoria = form.categoria.trim()
  return numero && categoria ? `${numero} · ${categoria}` : numero || categoria || '—'
})
const whatsappUrl = computed(() => `https://wa.me/55${soDigitos(form.telefone)}?text=${encodeURIComponent(`Meu protocolo de recadastramento no Queimados FC é ${protocolo.value}`)}`)
async function copiarProtocolo() { try { await navigator.clipboard.writeText(protocolo.value) } catch { /* clipboard indisponível */ } }
const descErro = (campo: string) => (erros[campo] ? `${campo}-erro` : undefined)
</script>

<template>
  <div>
    <section class="hero-recadastro qfc-section--dark">
      <div class="qfc-container">
        <p class="qfc-kicker">Quadro social</p>
        <h1>Recadastramento<br><span>de sócios</span></h1>
        <p class="intro">Sócio do Queimados, volte para casa! Atualize seus dados para o clube entrar em contato com você.</p>
      </div>
    </section>

    <section id="recadastro-topo" class="qfc-section">
      <div class="qfc-container recadastro">

        <!-- SUCESSO -->
        <div v-if="protocolo" class="sucesso" role="status" aria-live="polite">
          <p class="qfc-kicker">Tudo certo</p>
          <h2>Cadastro recebido!</h2>
          <p>Obrigado, {{ primeiroNome }}. A secretaria do clube vai entrar em contato pelo telefone informado.</p>
          <p class="protocolo">Seu protocolo: <strong>{{ protocolo }}</strong></p>
          <p v-if="emailStatus === 'Enviado' && form.email">Enviamos uma cópia para {{ form.email }}.</p>
          <p v-else>Guarde seu protocolo para acompanhar o recadastramento.</p>
          <div class="sucesso-acoes">
            <button type="button" class="qfc-button qfc-button--dark" @click="copiarProtocolo">Copiar protocolo</button>
            <a class="qfc-button qfc-button--outline sucesso-whatsapp" :href="whatsappUrl" target="_blank" rel="noopener">Enviar para meu WhatsApp</a>
          </div>
          <NuxtLink to="/" class="qfc-button qfc-button--dark">Voltar ao início</NuxtLink>
        </div>

        <!-- FORMULÁRIO -->
        <form v-else novalidate @submit.prevent="etapa < 3 ? avancar() : enviar()">
          <ol class="passos" aria-label="Etapas do cadastro">
            <li v-for="(nomeEtapa, i) in etapas" :key="nomeEtapa" :class="{ ativo: i === etapa, feito: i < etapa }" :aria-current="i === etapa ? 'step' : undefined">
              <span class="num">{{ i + 1 }}</span><span class="rotulo">{{ nomeEtapa }}</span>
            </li>
          </ol>
          <p class="etapa-texto">Etapa {{ etapa + 1 }} de 4 — <strong>{{ etapas[etapa] }}</strong></p>

          <!-- honeypot anti-spam -->
          <div class="honeypot" aria-hidden="true">
            <label for="site">Não preencha este campo</label>
            <input id="site" v-model="form.site" type="text" tabindex="-1" autocomplete="off">
          </div>

          <!-- ETAPA 1 -->
          <fieldset v-show="etapa === 0">
            <legend>Seus dados</legend>
            <div class="campo largo">
              <label for="nome">Nome completo *</label>
              <input id="nome" v-model="form.nome" type="text" autocomplete="name" maxlength="120" :aria-invalid="!!erros.nome" :aria-describedby="descErro('nome')">
              <p v-if="erros.nome" id="nome-erro" class="erro">{{ erros.nome }}</p>
            </div>
            <div class="campo">
              <label for="dataNascimento">Data de nascimento *</label>
              <input id="dataNascimento" v-model="form.dataNascimento" type="date" autocomplete="bday" :aria-invalid="!!erros.dataNascimento" :aria-describedby="descErro('dataNascimento')">
              <p v-if="erros.dataNascimento" id="dataNascimento-erro" class="erro">{{ erros.dataNascimento }}</p>
            </div>
            <div class="campo">
              <label for="cpf">CPF <small>(opcional)</small></label>
              <input id="cpf" v-model="form.cpf" type="text" inputmode="numeric" placeholder="000.000.000-00" :aria-invalid="!!erros.cpf" :aria-describedby="descErro('cpf') || 'cpf-ajuda'">
              <p v-if="erros.cpf" id="cpf-erro" class="erro">{{ erros.cpf }}</p>
              <p v-else id="cpf-ajuda" class="ajuda">Ajuda a encontrar seu cadastro antigo.</p>
            </div>
            <div class="campo largo">
              <label for="email">E-mail <small>(opcional)</small></label>
              <input id="email" v-model="form.email" type="email" autocomplete="email" maxlength="120" :aria-invalid="!!erros.email" :aria-describedby="descErro('email')">
              <p v-if="erros.email" id="email-erro" class="erro">{{ erros.email }}</p>
            </div>
          </fieldset>

          <!-- ETAPA 2 -->
          <fieldset v-show="etapa === 1">
            <legend>Seu título e contato</legend>
            <div class="campo">
              <label for="tituloNumero">Número do título *</label>
              <input id="tituloNumero" v-model="form.tituloNumero" type="text" inputmode="numeric" maxlength="20" :disabled="form.naoSeiNumero" :aria-invalid="!!erros.tituloNumero" :aria-describedby="descErro('tituloNumero')">
              <label class="check"><input v-model="form.naoSeiNumero" type="checkbox"> Não sei o número</label>
              <p v-if="erros.tituloNumero" id="tituloNumero-erro" class="erro">{{ erros.tituloNumero }}</p>
            </div>
            <div class="campo">
              <label for="categoria">Categoria do título *</label>
              <select id="categoria" v-model="form.categoria" :aria-invalid="!!erros.categoria" :aria-describedby="descErro('categoria')">
                <option value="" disabled>Escolha</option>
                <option v-for="c in categorias" :key="c" :value="c">{{ c }}</option>
              </select>
              <p v-if="erros.categoria" id="categoria-erro" class="erro">{{ erros.categoria }}</p>
            </div>
            <div class="campo">
              <label for="telefone">Telefone / WhatsApp *</label>
              <input id="telefone" v-model="form.telefone" type="tel" inputmode="numeric" autocomplete="tel" placeholder="(21) 99999-9999" :aria-invalid="!!erros.telefone" :aria-describedby="descErro('telefone')">
              <label class="check"><input v-model="form.whatsapp" type="checkbox"> Pode me chamar no WhatsApp</label>
              <p v-if="erros.telefone" id="telefone-erro" class="erro">{{ erros.telefone }}</p>
            </div>
          </fieldset>

          <!-- ETAPA 3 -->
          <fieldset v-show="etapa === 2">
            <legend>Endereço</legend>
            <div class="campo">
              <label for="cep">CEP *</label>
              <input id="cep" v-model="form.cep" type="text" inputmode="numeric" autocomplete="postal-code" placeholder="00000-000" :aria-invalid="!!erros.cep" :aria-describedby="descErro('cep') || 'cep-ajuda'">
              <p v-if="erros.cep" id="cep-erro" class="erro">{{ erros.cep }}</p>
              <p v-else id="cep-ajuda" class="ajuda">{{ buscandoCep ? 'Buscando endereço...' : 'Digite o CEP e preenchemos o resto para você.' }}</p>
            </div>
            <div class="campo largo">
              <label for="logradouro">Rua *</label>
              <input id="logradouro" v-model="form.logradouro" type="text" autocomplete="address-line1" maxlength="150" :aria-invalid="!!erros.logradouro" :aria-describedby="descErro('logradouro')">
              <p v-if="erros.logradouro" id="logradouro-erro" class="erro">{{ erros.logradouro }}</p>
            </div>
            <div class="campo">
              <label for="numero">Número *</label>
              <input id="numero" v-model="form.numero" type="text" inputmode="numeric" autocomplete="address-line1" maxlength="10" :aria-invalid="!!erros.numero" :aria-describedby="descErro('numero')">
              <p v-if="erros.numero" id="numero-erro" class="erro">{{ erros.numero }}</p>
            </div>
            <div class="campo">
              <label for="complemento">Complemento <small>(opcional)</small></label>
              <input id="complemento" v-model="form.complemento" type="text" autocomplete="address-line2" maxlength="60">
            </div>
            <div class="campo">
              <label for="bairro">Bairro *</label>
              <input id="bairro" v-model="form.bairro" type="text" maxlength="80" :aria-invalid="!!erros.bairro" :aria-describedby="descErro('bairro')">
              <p v-if="erros.bairro" id="bairro-erro" class="erro">{{ erros.bairro }}</p>
            </div>
            <div class="campo">
              <label for="cidade">Cidade *</label>
              <input id="cidade" v-model="form.cidade" type="text" autocomplete="address-level2" maxlength="80" :aria-invalid="!!erros.cidade" :aria-describedby="descErro('cidade')">
              <p v-if="erros.cidade" id="cidade-erro" class="erro">{{ erros.cidade }}</p>
            </div>
            <div class="campo">
              <label for="uf">Estado *</label>
              <select id="uf" v-model="form.uf" autocomplete="address-level1" :aria-invalid="!!erros.uf" :aria-describedby="descErro('uf')">
                <option v-for="u in ufs" :key="u" :value="u">{{ u }}</option>
              </select>
              <p v-if="erros.uf" id="uf-erro" class="erro">{{ erros.uf }}</p>
            </div>
          </fieldset>

          <!-- ETAPA 4 -->
          <fieldset v-show="etapa === 3">
            <legend>Dependentes</legend>
            <p class="ajuda largo">Cadastre cônjuge, filhos e outros dependentes do seu título (até 6). Se não tiver, é só pular.</p>

            <div v-for="(d, i) in form.dependentes" :key="i" class="dependente largo">
              <div class="dependente-topo">
                <h3>Dependente {{ i + 1 }}</h3>
                <button type="button" class="link-remover" @click="removerDependente(i)">Remover</button>
              </div>
              <div class="grade">
                <div class="campo largo">
                  <label :for="`dep${i}nome`">Nome completo *</label>
                  <input :id="`dep${i}nome`" v-model="d.nome" type="text" autocomplete="name" maxlength="120" :aria-invalid="!!erros[`dep${i}nome`]">
                  <p v-if="erros[`dep${i}nome`]" class="erro">{{ erros[`dep${i}nome`] }}</p>
                </div>
                <div class="campo">
                  <label :for="`dep${i}parentesco`">Parentesco *</label>
                  <select :id="`dep${i}parentesco`" v-model="d.parentesco" :aria-invalid="!!erros[`dep${i}parentesco`]">
                    <option value="" disabled>Escolha</option>
                    <option v-for="p in parentescos" :key="p" :value="p">{{ p }}</option>
                  </select>
                  <p v-if="erros[`dep${i}parentesco`]" class="erro">{{ erros[`dep${i}parentesco`] }}</p>
                </div>
                <div class="campo">
                  <label :for="`dep${i}dataNascimento`">Data de nascimento *</label>
                  <input :id="`dep${i}dataNascimento`" v-model="d.dataNascimento" type="date" autocomplete="bday" :aria-invalid="!!erros[`dep${i}dataNascimento`]">
                  <p v-if="erros[`dep${i}dataNascimento`]" class="erro">{{ erros[`dep${i}dataNascimento`] }}</p>
                </div>
              </div>
            </div>

            <button v-if="form.dependentes.length < 6" type="button" class="qfc-button qfc-button--outline largo" @click="addDependente">+ Adicionar dependente</button>

            <div class="resumo largo">
              <h3>Confira seus dados</h3>
              <dl>
                <dt>Nome</dt><dd>{{ form.nome || '—' }}</dd>
                <dt>Nascimento</dt><dd>{{ formatarData(form.dataNascimento) }}</dd>
                <dt>CPF</dt><dd>{{ form.cpf ? `***.${soDigitos(form.cpf).slice(3, 6)}.${soDigitos(form.cpf).slice(6, 9)}-**` : '—' }}</dd>
                <dt>E-mail</dt><dd>{{ form.email || '—' }}</dd>
                <dt>Título</dt><dd>{{ tituloResumo }}</dd>
                <dt>Telefone</dt><dd>{{ form.telefone || '—' }}</dd>
                <dt>Endereço</dt><dd>{{ form.logradouro }}, {{ form.numero }} {{ form.complemento }} — {{ form.bairro }}, {{ form.cidade }}/{{ form.uf }}</dd>
                <dt>Dependentes</dt><dd>{{ form.dependentes.length }}</dd>
              </dl>
            </div>

            <div class="campo largo">
              <label class="check consentimento">
                <input id="consentimento" v-model="form.consentimento" type="checkbox" :aria-invalid="!!erros.consentimento" :aria-describedby="descErro('consentimento')">
                Autorizo o Queimados Futebol Clube a usar estes dados somente para a gestão do quadro social e para entrar em contato comigo, conforme a <NuxtLink to="/privacidade">política de privacidade</NuxtLink> (LGPD).
              </label>
              <p v-if="erros.consentimento" id="consentimento-erro" class="erro">{{ erros.consentimento }}</p>
            </div>
          </fieldset>

          <p v-if="erroGeral" class="erro-geral" role="alert">{{ erroGeral }}</p>

          <div class="acoes">
            <button v-if="etapa > 0" type="button" class="qfc-button qfc-button--outline" :disabled="enviando" @click="voltar">Voltar</button>
            <button type="submit" class="qfc-button" :disabled="enviando">
              {{ etapa < 3 ? 'Continuar' : (enviando ? 'Enviando...' : 'Enviar cadastro') }}
            </button>
          </div>
        </form>
      </div>
    </section>
  </div>
</template>

<style scoped>
.hero-recadastro {
  background:
    repeating-linear-gradient(-55deg, rgba(255,255,255,.06) 0 2px, transparent 2px 46px),
    var(--qfc-preto);
  color: var(--qfc-branco);
  padding: clamp(3rem, 8vw, 6rem) 0 clamp(2.5rem, 6vw, 4rem);
}
.hero-recadastro h1 {
  font-family: var(--qfc-fonte-titulo); text-transform: uppercase;
  font-size: clamp(2.6rem, 9vw, 6rem); line-height: .92; margin: .5rem 0 1rem;
}
.hero-recadastro h1 span { color: transparent; -webkit-text-stroke: 2px #fff; }
.hero-recadastro .intro { font-size: 1.15rem; max-width: 38ch; color: #d6d6d6; }

.recadastro { max-width: 820px; }
form { display: grid; gap: 1.5rem; }

.passos { list-style: none; padding: 0; margin: 0; display: grid; grid-template-columns: repeat(4, 1fr); gap: .5rem; }
.passos li { border-top: 6px solid #d9d9d9; padding-top: .6rem; display: flex; gap: .5rem; align-items: baseline; color: #5a5a5a; }
.passos li.feito { border-color: #6b6b6b; }
.passos li.ativo { border-color: var(--qfc-preto); color: var(--qfc-preto); font-weight: 700; }
.passos .num { font-family: var(--qfc-fonte-titulo); font-size: 1.4rem; }
.etapa-texto { font-size: 1.05rem; margin: 0; }

fieldset { border: 0; padding: 0; margin: 0; display: grid; grid-template-columns: 1fr 1fr; gap: 1.25rem 1.5rem; }
legend { font-family: var(--qfc-fonte-titulo); text-transform: uppercase; font-size: clamp(1.8rem, 5vw, 2.6rem); margin-bottom: 1rem; }
.largo { grid-column: 1 / -1; }

.campo { display: flex; flex-direction: column; gap: .4rem; }
label { font-weight: 700; font-size: 1.05rem; }
label small { font-weight: 400; color: #4a4a4a; }
input[type="text"], input[type="email"], input[type="tel"], input[type="date"], select {
  font: inherit; font-size: 1.1rem; min-height: 56px; padding: .75rem 1rem;
  border: 2px solid var(--qfc-preto); border-radius: 0; background: #fff; color: var(--qfc-preto); width: 100%;
}
input:disabled { background: #eee; border-color: #999; }
input:focus-visible, select:focus-visible { outline: 3px solid var(--qfc-preto); outline-offset: 3px; }
input[aria-invalid="true"], select[aria-invalid="true"] { border-color: #b00020; border-width: 3px; }

.check { display: flex; gap: .75rem; align-items: flex-start; font-weight: 400; cursor: pointer; padding: .4rem 0; }
.check input { width: 26px; height: 26px; flex: none; accent-color: var(--qfc-preto); margin-top: .1rem; }
.consentimento { display: block; font-size: 1rem; line-height: 1.5; }
.consentimento input { float: left; margin: .1rem .75rem 0 0; }
.consentimento a { white-space: nowrap; }

.ajuda { color: #3f3f3f; font-size: .95rem; margin: 0; }
.erro { color: #b00020; font-weight: 700; font-size: .95rem; margin: 0; }
.erro::before { content: "⚠ "; }
.erro-geral { background: #fde8eb; border-left: 6px solid #b00020; padding: 1rem; font-weight: 700; margin: 0; }

.dependente { border: 2px solid var(--qfc-preto); padding: 1.25rem; }
.dependente-topo { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1rem; }
.dependente h3 { font-family: var(--qfc-fonte-titulo); text-transform: uppercase; font-size: 1.4rem; margin: 0; }
.dependente .grade { display: grid; grid-template-columns: 1fr 1fr; gap: 1rem 1.5rem; }
.link-remover { background: none; border: 0; text-decoration: underline; font: inherit; font-weight: 700; color: #b00020; cursor: pointer; min-height: 48px; padding: 0 .5rem; }

.resumo { background: var(--qfc-gelo); padding: 1.25rem 1.5rem; }
.resumo h3 { font-family: var(--qfc-fonte-titulo); text-transform: uppercase; margin: 0 0 .75rem; }
.resumo dl { display: grid; grid-template-columns: max-content 1fr; gap: .4rem 1rem; margin: 0; }
.resumo dt { font-weight: 700; }
.resumo dd { margin: 0; }

.acoes { display: flex; gap: 1rem; justify-content: space-between; }
.acoes .qfc-button { min-height: 56px; min-width: 180px; font-size: 1.05rem; cursor: pointer; }
.acoes .qfc-button:only-child { margin-left: auto; }
.acoes .qfc-button--outline, .sucesso-whatsapp { color: var(--qfc-preto); background: #fff; }
.qfc-button:disabled { opacity: .6; cursor: wait; }

.sucesso { text-align: center; padding: 2rem 0; }
.sucesso h2 { font-family: var(--qfc-fonte-titulo); text-transform: uppercase; font-size: clamp(2.2rem, 7vw, 4rem); margin: .5rem 0 1rem; }
.sucesso p { font-size: 1.15rem; margin-inline: auto; }
.protocolo { background: var(--qfc-gelo); display: inline-block; padding: .75rem 1.5rem; margin: 1rem 0 2rem; }
.sucesso-acoes { display: flex; flex-wrap: wrap; gap: 1rem; justify-content: center; margin: 1rem 0 1.25rem; }
.sucesso-acoes .qfc-button { min-height: 52px; }

.honeypot { position: absolute; left: -9999px; width: 1px; height: 1px; overflow: hidden; }

@media (max-width: 640px) {
  fieldset, .dependente .grade { grid-template-columns: 1fr; }
  .passos .rotulo { display: none; }
  .acoes { flex-direction: column-reverse; }
  .acoes .qfc-button { width: 100%; }
}
@media (prefers-reduced-motion: reduce) { * { scroll-behavior: auto !important; } }
</style>
