export const useConteudo = () => ({
  clube: () => import('../../../content/clube.json'),
  historia: () => import('../../../content/historia.json'),
  jogos: () => import('../../../content/jogos.json'),
})
