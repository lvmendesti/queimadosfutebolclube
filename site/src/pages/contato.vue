<script setup lang="ts">
const { clube } = useSiteConteudo()
const confirmado = (item: { confirmar?: boolean } | null | undefined) => Boolean(item && item.confirmar !== true)
const instagram = clube.redes_sociais.instagram
const temWhatsApp = Boolean((clube as any).contato?.whatsapp)
const temEmail = Boolean((clube as any).contato?.email)
useSeoMeta({ title: 'Contato | Queimados FC', description: 'Canais oficiais de contato do Queimados Futebol Clube.' })
</script>
<template><ContentPage eyebrow="Fale com o clube" title="Contato" intro="Na fase 1, não há formulário: use os canais oficiais abaixo."><div class="qfc-grid qfc-grid--3"><a v-if="temWhatsApp" class="qfc-card contact-link" :href="`https://wa.me/${(clube as any).contato.whatsapp}`">WhatsApp da secretaria</a><a v-if="temEmail" class="qfc-card contact-link" :href="`mailto:${(clube as any).contato.email}`">E-mail do clube</a><a class="qfc-card contact-link" :href="instagram" target="_blank" rel="noopener">Instagram oficial</a></div><p v-if="!temWhatsApp && !temEmail" class="qfc-muted">WhatsApp e e-mail ainda não foram informados no conteúdo do clube; por enquanto, fale conosco pelo Instagram oficial.</p><div class="qfc-card"><h2>Endereço</h2><p v-if="confirmado(clube.sede_endereco)">{{ clube.sede_endereco.valor }}</p><p v-else>Endereço aguardando confirmação da diretoria.</p></div></ContentPage></template>
<style scoped>.contact-link { display: block; font-weight: 800; text-decoration: none; }</style>
