import { mergeProps, useSSRContext } from "vue";
import { ssrRenderAttrs } from "vue/server-renderer";
import { _ as _export_sfc } from "../server.mjs";
import "ofetch";
import "#internal/nuxt/paths";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/hookable/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unctx/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/h3/dist/index.mjs";
import "vue-router";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/radix3/dist/index.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/defu/dist/defu.mjs";
import "D:/__Projetos/QFC/queimadosfutebolclube/node_modules/ufo/dist/index.mjs";
const _sfc_main = {};
function _sfc_ssrRender(_ctx, _push, _parent, _attrs) {
  _push(`<section${ssrRenderAttrs(mergeProps({ class: "qfc-container page" }, _attrs))} data-v-f1716c9e><h1 class="qfc-titulo" data-v-f1716c9e>Escudo, cores e hino</h1><p data-v-f1716c9e>O escudo oficial será inserido quando enviado pelo clube.</p></section>`);
}
const _sfc_setup = _sfc_main.setup;
_sfc_main.setup = (props, ctx) => {
  const ssrContext = useSSRContext();
  (ssrContext.modules || (ssrContext.modules = /* @__PURE__ */ new Set())).add("pages/o-clube/escudo-cores-hino.vue");
  return _sfc_setup ? _sfc_setup(props, ctx) : void 0;
};
const escudoCoresHino = /* @__PURE__ */ _export_sfc(_sfc_main, [["ssrRender", _sfc_ssrRender], ["__scopeId", "data-v-f1716c9e"]]);
export {
  escudoCoresHino as default
};
//# sourceMappingURL=escudo-cores-hino-CCVR8839.js.map
