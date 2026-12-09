# Segurança e LGPD — separação da base

Princípio: **o que é público não toca no que é pessoal.** Se o site for invadido, não há dado de
sócio nele. Se uma parte do sistema for comprometida, ela só alcança o mínimo.

## 1. Três zonas separadas

| Zona | Endereço | O que tem | Quem entra | Dados pessoais |
| --- | --- | --- | --- | --- |
| Pública | queimadosfutebolclube.com.br | Site estático (HTML) | Qualquer pessoa | **Nenhum.** Sem banco, sem login |
| Sócio | socio.queimadosfutebolclube.com.br | Área do sócio | Sócio com login | Só os do próprio sócio |
| Administração | admin.queimadosfutebolclube.com.br | Painel da diretoria | Staff com login + 2FA obrigatório | Conforme o perfil |

- O site estático é gerado e copiado para `public_html`; ele não consulta o banco em tempo real.
- Formulários do site (contato, "quero ser sócio") enviam para uma rota da API do sistema com
  anti-robô e limite de envios; o site não guarda nada.
- Painel administrativo: entrada separada da área do sócio, fora de buscadores (`noindex`),
  sessão curta (30 min sem uso), 2FA para todos, bloqueio após tentativas erradas.
  Se possível, restringir por IP ou exigir VPN para perfis de tesouraria e administrador.

## 2. Bancos de dados separados, cada um com seu usuário

| Banco | Conteúdo | Usuário MySQL e permissão |
| --- | --- | --- |
| `qfc_conteudo` | Notícias, jogos, elenco público, planos | `app_conteudo`: leitura/escrita só aqui. O gerador do site só lê |
| `qfc_socios` | Cadastro, dependentes, consentimentos, carteirinhas | `app_socios`: só aqui |
| `qfc_financeiro` | Cobranças, lançamentos, comprovantes | `app_financeiro`: só aqui; referencia o sócio só pelo ID |
| `qfc_auditoria` | Registro de quem fez o quê | `app_auditoria`: só INSERT e SELECT; ninguém apaga ou altera |

- Nenhum usuário do banco com permissão de administrador na aplicação.
- Arquivos enviados (fotos, comprovantes, documentos) fora de `public_html`, servidos só por rota autenticada.

## 3. Proteção dos dados pessoais

- **Criptografia de campo** para CPF, telefone, endereço, data de nascimento e foto de documento
  (casts criptografados do Laravel). Busca por CPF via hash (índice cego), nunca por texto aberto.
- **Cartão de crédito nunca passa pelo nosso banco:** tokenização no gateway; guardamos só o token
  e os 4 últimos dígitos. Pix e boleto gerados pelo gateway.
- QR Code da carteirinha leva um código assinado, sem nome nem CPF.
- Logs e mensagens de erro sem dado pessoal; e-mails ao sócio sem CPF completo.
- Chave de criptografia (`APP_KEY` e chaves de campo) só no `.env` do servidor, fora de
  `public_html`, com cópia guardada em cofre da diretoria. Perder a chave = perder os dados.
- HTTPS obrigatório, HSTS, cabeçalhos de segurança (CSP, X-Frame-Options, Referrer-Policy).

## 4. Hospedagem e contas

- O plano Premium (compartilhado) serve bem para o **site estático**.
- Para o **sistema com dados pessoais e pagamentos**, avaliar na fase 2 um plano com isolamento
  próprio (Cloud ou VPS da Hostinger): ambiente só do clube, controle de firewall e backups.
  Decisão da diretoria, com cotação.
- 2FA em todas as contas críticas: Hostinger, Registro/registrador, gateway, e-mails, GitHub.
- Cada pessoa com sua conta (nada de senha compartilhada); retirar acessos no mesmo dia em que
  alguém sai da diretoria ou do staff.
- Senhas em gerenciador de senhas do clube.

## 5. Backup e recuperação

- Backup diário dos bancos, criptografado, com cópia fora da Hostinger.
- Guardar 30 dias de cópias diárias e 12 mensais.
- Teste de restauração todo mês, registrado.

## 6. LGPD na prática

### Inventário de dados (preencher com a diretoria)
| Dado | Finalidade | Base legal (a validar) | Quem acessa | Guarda |
| --- | --- | --- | --- | --- |
| Nome, e-mail, telefone | Cadastro e contato com o sócio | Execução de contrato | Secretaria | Enquanto sócio + prazo a definir |
| CPF | Emissão de cobrança e recibo | Execução de contrato / obrigação legal | Tesouraria, gateway | Prazo fiscal |
| Endereço | Envio de cartão PVC, cobrança | Execução de contrato | Secretaria | Enquanto sócio |
| Foto | Carteirinha | Execução de contrato | Secretaria, o próprio sócio | Enquanto sócio |
| Dados de menores | Plano família/dependente | Consentimento do responsável | Secretaria | Enquanto vinculado |
| Histórico de pagamentos | Controle financeiro e prestação de contas | Obrigação legal / legítimo interesse | Tesouraria | Prazo fiscal |

### Obrigações a cumprir antes de abrir o cadastro
- Política de privacidade e termos de adesão publicados.
- Encarregado de dados (DPO) nomeado, com e-mail de contato (ex.: privacidade@).
- Canal para o titular ver, corrigir, exportar e pedir exclusão dos dados.
- Consentimento do responsável legal para menores de 18 anos.
- Regras de retenção: ao sair, o sócio tem dados anonimizados, exceto o que a lei manda guardar.

### Plano de resposta a incidente
1. Quem detectar avisa o encarregado e o administrador do sistema imediatamente.
2. Conter: trocar senhas e chaves, bloquear acessos, preservar logs.
3. Avaliar se há risco ou dano relevante aos titulares.
4. Se houver, comunicar a ANPD e os titulares em até **3 dias úteis** do conhecimento
   (Resolução CD/ANPD nº 15/2024), com complemento em até 20 dias úteis.
   Verificar com o advogado se o clube se enquadra como agente de pequeno porte (prazos diferenciados).
5. Registrar todo incidente, comunicado ou não, e guardar o registro por pelo menos 5 anos.

Este documento orienta a parte técnica e não substitui parecer jurídico.
