import { hasInjectionContext, inject } from "vue";
import { useSeoMeta as useSeoMeta$1, headSymbol, useHead as useHead$1 } from "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/@unhead/vue/dist/index.mjs";
import { u as useNuxtApp } from "../server.mjs";
function injectHead(nuxtApp) {
  var _a;
  const nuxt = nuxtApp || useNuxtApp();
  return ((_a = nuxt.ssrContext) == null ? void 0 : _a.head) || nuxt.runWithContext(() => {
    if (hasInjectionContext()) {
      const head = inject(headSymbol);
      if (!head) {
        throw new Error("[nuxt] [unhead] Missing Unhead instance.");
      }
      return head;
    }
  });
}
function useHead(input, options = {}) {
  const head = injectHead(options.nuxt);
  return useHead$1(input, { head, ...options });
}
function useSeoMeta(input, options = {}) {
  const head = injectHead(options.nuxt);
  return useSeoMeta$1(input, { head, ...options });
}
export {
  useSeoMeta as a,
  useHead as u
};
//# sourceMappingURL=v4-GMCAskoe.js.map
