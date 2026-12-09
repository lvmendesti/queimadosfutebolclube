export default defineNuxtConfig({
  srcDir: 'src/',
  devtools: { enabled: false },
  ssr: true,
  experimental: { payloadExtraction: false },
  css: ['@qfc/identidade/componentes.css'],
  nitro: { prerender: { crawlLinks: true } },
  routeRules: { '/**': { prerender: true } },
  typescript: { strict: true, typeCheck: true },
})
