import { _ as __nuxt_component_0 } from "./nuxt-link-CDXA1nR_.js";
import { defineComponent, withCtx, createTextVNode, useSSRContext } from "vue";
import { ssrRenderAttr, ssrRenderComponent } from "vue/server-renderer";
import { a as useSeoMeta } from "./v4-GMCAskoe.js";
import { _ as _export_sfc } from "../server.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/ufo/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/@unhead/vue/dist/index.mjs";
import "ofetch";
import "#internal/nuxt/paths";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/hookable/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unctx/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/h3/dist/index.mjs";
import "vue-router";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/radix3/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/defu/dist/defu.mjs";
const _imports_0 = "data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAzMjAgNDAwIiByb2xlPSJpbWciIGFyaWEtbGFiZWxsZWRieT0idGl0dWxvIj4KICA8dGl0bGUgaWQ9InRpdHVsbyI+TWFyY2Fkb3IgdGVtcG9yw6FyaW8gZG8gZXNjdWRvIGRvIFF1ZWltYWRvcyBGdXRlYm9sIENsdWJlPC90aXRsZT4KICA8cmVjdCB3aWR0aD0iMzIwIiBoZWlnaHQ9IjQwMCIgZmlsbD0iIzBhMGEwYSIvPgogIDx0ZXh0IHg9IjE2MCIgeT0iMjA1IiBmaWxsPSIjZmZmIiBmb250LWZhbWlseT0iQXJpYWwsc2Fucy1zZXJpZiIgZm9udC1zaXplPSIzOCIgdGV4dC1hbmNob3I9Im1pZGRsZSI+RVNDVURPPC90ZXh0Pgo8L3N2Zz4K";
const _sfc_main = /* @__PURE__ */ defineComponent({
  __name: "index",
  __ssrInlineRender: true,
  setup(__props) {
    useSeoMeta({ title: "Queimados Futebol Clube", description: "Site oficial do Queimados Futebol Clube." });
    return (_ctx, _push, _parent, _attrs) => {
      const _component_NuxtLink = __nuxt_component_0;
      _push(`<!--[--><section class="hero" data-v-643d306f><div class="qfc-container" data-v-643d306f><img${ssrRenderAttr("src", _imports_0)} alt="Marcador temporário do escudo" class="escudo" data-v-643d306f><p class="eyebrow" data-v-643d306f>Desde 1922 · Dragão da Baixada</p><h1 data-v-643d306f>Queimados Futebol Clube</h1><div class="actions" data-v-643d306f>`);
      _push(ssrRenderComponent(_component_NuxtLink, {
        class: "button button-light",
        to: "/socio-torcedor"
      }, {
        default: withCtx((_, _push2, _parent2, _scopeId) => {
          if (_push2) {
            _push2(`Seja sócio`);
          } else {
            return [
              createTextVNode("Seja sócio")
            ];
          }
        }),
        _: 1
      }, _parent));
      _push(ssrRenderComponent(_component_NuxtLink, {
        class: "button button-outline",
        to: "/futebol/jogos"
      }, {
        default: withCtx((_, _push2, _parent2, _scopeId) => {
          if (_push2) {
            _push2(`Próximo jogo`);
          } else {
            return [
              createTextVNode("Próximo jogo")
            ];
          }
        }),
        _: 1
      }, _parent));
      _push(`</div></div></section><section class="qfc-container intro" data-v-643d306f><h2 class="qfc-titulo" data-v-643d306f>Etapa 0</h2><p data-v-643d306f>Estrutura inicial do site público. Conteúdo e páginas serão preenchidos nas próximas etapas.</p></section><!--]-->`);
    };
  }
});
const _sfc_setup = _sfc_main.setup;
_sfc_main.setup = (props, ctx) => {
  const ssrContext = useSSRContext();
  (ssrContext.modules || (ssrContext.modules = /* @__PURE__ */ new Set())).add("pages/index.vue");
  return _sfc_setup ? _sfc_setup(props, ctx) : void 0;
};
const index = /* @__PURE__ */ _export_sfc(_sfc_main, [["__scopeId", "data-v-643d306f"]]);
export {
  index as default
};
//# sourceMappingURL=pages-BwpgSHWh.js.map
