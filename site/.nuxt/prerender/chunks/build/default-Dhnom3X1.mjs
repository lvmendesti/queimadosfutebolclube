import { _ as __nuxt_component_0 } from './nuxt-link-CDXA1nR_.mjs';
import { mergeProps, withCtx, createTextVNode, useSSRContext } from 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/vue/index.mjs';
import { ssrRenderAttrs, ssrRenderComponent, ssrRenderSlot } from 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/vue/server-renderer/index.mjs';
import { _ as _export_sfc } from './server.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/ufo/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/ofetch/dist/node.mjs';
import '../_/renderer.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/vue-bundle-renderer/dist/runtime.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/h3/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/destr/dist/index.mjs';
import '../_/nitro.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/hookable/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/node-mock-http/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unstorage/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unstorage/drivers/fs.mjs';
import 'file:///D:/__Projetos/QFC/queimadosfutebolclube/node_modules/nuxt/dist/core/runtime/nitro/utils/cache-driver.js';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unstorage/drivers/fs-lite.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/ohash/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/klona/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/defu/dist/defu.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/scule/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/radix3/dist/index.mjs';
import 'node:fs';
import 'node:url';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/pathe/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unhead/dist/server.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/devalue/index.js';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unhead/dist/plugins.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unhead/dist/utils.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/unctx/dist/index.mjs';
import 'file://D:/__Projetos/QFC/queimadosfutebolclube/node_modules/vue-router/dist/vue-router.node.mjs';

const _sfc_main = {};
function _sfc_ssrRender(_ctx, _push, _parent, _attrs) {
  const _component_NuxtLink = __nuxt_component_0;
  _push(`<div${ssrRenderAttrs(mergeProps({ class: "site-shell" }, _attrs))} data-v-ae88c0ae><header class="site-header" data-v-ae88c0ae>`);
  _push(ssrRenderComponent(_component_NuxtLink, {
    to: "/",
    class: "brand"
  }, {
    default: withCtx((_, _push2, _parent2, _scopeId) => {
      if (_push2) {
        _push2(`Queimados Futebol Clube`);
      } else {
        return [
          createTextVNode("Queimados Futebol Clube")
        ];
      }
    }),
    _: 1
  }, _parent));
  _push(`<nav aria-label="Navega\xE7\xE3o principal" data-v-ae88c0ae>`);
  _push(ssrRenderComponent(_component_NuxtLink, { to: "/o-clube/historia" }, {
    default: withCtx((_, _push2, _parent2, _scopeId) => {
      if (_push2) {
        _push2(`O clube`);
      } else {
        return [
          createTextVNode("O clube")
        ];
      }
    }),
    _: 1
  }, _parent));
  _push(ssrRenderComponent(_component_NuxtLink, { to: "/futebol/jogos" }, {
    default: withCtx((_, _push2, _parent2, _scopeId) => {
      if (_push2) {
        _push2(`Futebol`);
      } else {
        return [
          createTextVNode("Futebol")
        ];
      }
    }),
    _: 1
  }, _parent));
  _push(ssrRenderComponent(_component_NuxtLink, { to: "/noticias" }, {
    default: withCtx((_, _push2, _parent2, _scopeId) => {
      if (_push2) {
        _push2(`Not\xEDcias`);
      } else {
        return [
          createTextVNode("Not\xEDcias")
        ];
      }
    }),
    _: 1
  }, _parent));
  _push(ssrRenderComponent(_component_NuxtLink, { to: "/socio-torcedor" }, {
    default: withCtx((_, _push2, _parent2, _scopeId) => {
      if (_push2) {
        _push2(`Seja s\xF3cio`);
      } else {
        return [
          createTextVNode("Seja s\xF3cio")
        ];
      }
    }),
    _: 1
  }, _parent));
  _push(`</nav></header><main data-v-ae88c0ae>`);
  ssrRenderSlot(_ctx.$slots, "default", {}, null, _push, _parent);
  _push(`</main><footer class="site-footer" data-v-ae88c0ae><strong data-v-ae88c0ae>Queimados Futebol Clube</strong><span data-v-ae88c0ae>Desde 1922 \xB7 Drag\xE3o da Baixada</span>`);
  _push(ssrRenderComponent(_component_NuxtLink, { to: "/privacidade" }, {
    default: withCtx((_, _push2, _parent2, _scopeId) => {
      if (_push2) {
        _push2(`Privacidade`);
      } else {
        return [
          createTextVNode("Privacidade")
        ];
      }
    }),
    _: 1
  }, _parent));
  _push(`</footer></div>`);
}
const _sfc_setup = _sfc_main.setup;
_sfc_main.setup = (props, ctx) => {
  const ssrContext = useSSRContext();
  (ssrContext.modules || (ssrContext.modules = /* @__PURE__ */ new Set())).add("layouts/default.vue");
  return _sfc_setup ? _sfc_setup(props, ctx) : void 0;
};
const _default = /* @__PURE__ */ _export_sfc(_sfc_main, [["ssrRender", _sfc_ssrRender], ["__scopeId", "data-v-ae88c0ae"]]);

export { _default as default };
//# sourceMappingURL=default-Dhnom3X1.mjs.map
