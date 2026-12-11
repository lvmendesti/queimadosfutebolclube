export default defineNuxtConfig({
  srcDir: 'src/',
  compatibilityDate: '2026-12-09',
  devtools: { enabled: false },
  ssr: true,
  experimental: { payloadExtraction: false },
  css: ['@qfc/identidade/componentes.css', '@qfc/identidade/melhorias.css'],
  imports: { dirs: ['src/composables'] },
  runtimeConfig: {
    public: {
      socioApiBaseUrl: 'https://api.queimadosfutebolclube.com.br'
    }
  },
  routeRules: { '/**': { prerender: true } },
  app: { head: { meta: [{ name: 'theme-color', content: '#0a0a0a' }] } },
  typescript: { strict: true, typeCheck: true },
})
