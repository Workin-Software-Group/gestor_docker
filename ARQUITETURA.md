# Arquitetura do Workin Gestor

Este documento existe pra responder "por que isso foi feito assim" sem precisar arqueologar
commits. Decisões óbvias (por que usar Blazor, por que MudBlazor) não estão aqui — só as que
não são óbvias olhando o código isoladamente.

## Os 3 projetos

```
WorkinGestor.Web             UI (páginas Razor, layout, componentes)
WorkinGestor.Application     Contratos: interfaces de serviço + DTOs. Sem HTTP, sem Blazor.
WorkinGestor.Infrastructure  Implementações concretas (HttpClient, AuthStateProvider, storage)
```

`Web` só conhece interfaces de `Application`, nunca implementações de `Infrastructure`
diretamente — a ligação acontece só no `DependencyInjection.cs`. Isso existe pra permitir trocar
a fonte de dados (por exemplo, mockar serviços em teste) sem tocar em UI. Cada área de domínio
(Users, Categories, Withdrawals, AuditLog, Requests...) tem uma pasta espelhada nos dois
projetos — ao adicionar uma tela nova, é esse o padrão a seguir (veja o README pra um exemplo
passo a passo).

**Não reorganizamos essa estrutura na modernização de 2026-09** porque ela já está limpa e
consistente — o único ruído que existia (a área inteira de Prestador, com Portfolio, Proposals,
Providers, Reviews, Schedule, Services, Wallet) foi removido por completo, não reorganizado,
porque prestadores pararam de ter acesso ao Gestor (ver seção "Quem acessa o Gestor").

## Quem acessa o Gestor

Só contas `is_admin = TRUE` e `is_ativo = TRUE`. Prestadores e clientes usam exclusivamente o
app mobile — não existe mais nenhuma tela de "área do prestador" dentro do Gestor.

O login do Gestor bate em `POST /auth/gestor/login`, um endpoint **separado** do login do app
(`POST /auth/login`). O motivo: o JWT emitido carrega um claim `aud` (`"app"` ou `"gestor"`), e
toda rota `/admin/*` da API exige `aud == "gestor"` além de `is_admin`. Isso significa que um
token do app — mesmo de uma conta que é admin — não funciona nas rotas administrativas. É
defesa em profundidade: mesmo se um token do app vazar, ele não abre o Gestor.

`WorkinAuthStateProvider` não faz mais nenhuma sondagem pós-login (o antigo padrão de chamar
`GET /admin/metrics` pra "descobrir" se o usuário é admin foi removido) — se o login no endpoint
dedicado deu certo, a conta já é admin por definição do próprio backend.

## O envelope de erro tem dois formatos — e isso é esperado

A API tem dois jeitos de responder erro, e os dois são legítimos, não um bug a corrigir na API:

- Endpoints que chamam `error_response()` devolvem `{"error": {code, message, field}}`.
- Erros levantados como `HTTPException` dentro de dependencies (token inválido, sem permissão,
  conta inativa, 404 do FastAPI) caem no handler padrão do framework e viram
  `{"detail": ...}` — às vezes um objeto `{code, message}`, às vezes uma string simples
  (`"Not authenticated"`), às vezes uma lista de erros de validação do Pydantic (422).

**Não mudamos isso na API** porque ela também é consumida pelo app mobile, e não temos
visibilidade do código do app pra garantir que uma mudança no contrato de erro não quebre o
parsing de erro dele. Em vez disso, `WorkinApiClient.TryParseErrorAsync` (em
`Infrastructure/Api/WorkinApiClient.cs`) entende os dois formatos e os três subtipos de
`detail`, isolando essa inconsistência inteiramente do lado do Gestor. Se um dia a API for
unificada, esse método continua funcionando sem alteração (ele tenta `"error"` primeiro,
depois `"detail"`).

## Paginação: cursor, não offset

Toda listagem administrativa usa `?cursor=<criado_em ISO>&limit=N`, nunca `?page=N`. O cursor é
sempre o timestamp `criado_em` do último item da página anterior; a query seguinte faz
`WHERE criado_em < cursor`. Isso evita duplicar/pular itens quando novas linhas são inseridas
entre duas chamadas — o problema clássico de paginação por offset em uma tabela que cresce.
Toda tela nova de listagem deve seguir esse mesmo padrão (veja `Admin/Users.razor` como
referência).

## Auditoria (`logs_atividade`)

`app/core/audit.py::log_activity()` grava uma linha por ação administrativa relevante
(ativar/desativar conta, decisão de KYC, resolução de disputa, CRUD de categoria, processamento
de saque, cancelamento de solicitação). A chamada acontece **antes** do `db.commit()` do
endpoint, então entra na mesma transação — se o commit falhar, o log não fica órfão.
`GET /admin/logs` (tela `/admin/auditoria`) é a única forma de ler esse histórico hoje; não há
retenção/expurgo automático configurado.

## Exportação CSV

`WorkinGestor.Web/Components/CsvExport.cs` é o único lugar que sabe montar CSV e disparar
download (via `wwwroot/js/download.js`, um blob em base64 — Blazor Server não tem acesso a
filesystem do navegador). Toda tela de exportação usa o filtro atualmente aplicado na tela,
pagina internamente até um teto de 2000 linhas (evita payload gigante numa exportação sem
filtro) e nunca modifica o cursor de paginação visível na tabela — usa uma cópia do filtro.

## Pendências conhecidas (não resolvidas nesta rodada)

- **Drift no Alembic**: `alembic_version` no banco real (`c3f0a9d2b7e1`) não existe no
  histórico de migrations do repositório. Precisa de decisão de negócio antes de mexer — não é
  algo pra "consertar" sem entender o que gerou essa migration não versionada.
- **Tabela `payments`**: existe no banco (schema do Mercado Pago), mas nenhum model SQLAlchemy
  nem router a referencia. Confirmado como resquício abandonado — não construir nada em cima
  dela sem antes decidir se ela deve ser removida via migration própria.
- **Sem CI**: build e testes só rodam manualmente. Não configuramos pipeline nesta rodada por
  não ter sido priorizado; ver relatório de auditoria de 2026-09-22 pra detalhes.
