<script setup lang="ts">
import { useToast } from '../composables/useToast'
const toast = useToast()
</script>
<template><div v-if="toast.mensagem" class="toast" :class="toast.tipo" role="status">{{ toast.mensagem }}</div></template>
