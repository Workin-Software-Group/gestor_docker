# Workin Gestor

Painel web administrativo da plataforma **Workin**, um marketplace que conecta clientes a prestadores de serviço. O Gestor é a ferramenta usada pela equipe administrativa para acompanhar a operação, moderar a plataforma e cuidar das finanças. Ele consome a mesma API REST (FastAPI) usada pelo app mobile.

> Projeto desenvolvido como Trabalho de Conclusão de Curso (TCC 2026).

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![Blazor Server](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor)
![MudBlazor](https://img.shields.io/badge/MudBlazor-9.4-594AE2)
![Docker](https://img.shields.io/badge/Docker-pronto-2496ED?logo=docker)

---

## Sumário

- [Funcionalidades](#funcionalidades)
- [Tecnologias](#tecnologias)
- [Como rodar](#como-rodar)
  - [Opção A: Docker (recomendado)](#opção-a-docker-recomendado)
  - [Opção B: .NET local (desenvolvimento)](#opção-b-net-local-desenvolvimento)
- [Criando o primeiro administrador](#criando-o-primeiro-administrador)
- [Guia de uso](#guia-de-uso)
- [Configuração](#configuração)
- [Deploy em servidor (Nginx + HTTPS)](#deploy-em-servidor-nginx--https)
- [Como foi feito](#como-foi-feito)
  - [Arquitetura em 3 camadas](#arquitetura-em-3-camadas)
  - [Estrutura de pastas](#estrutura-de-pastas)
  - [Autenticação](#autenticação)
  - [Comunicação com a API](#comunicação-com-a-api)
  - [Paginação por cursor](#paginação-por-cursor)
  - [Interface](#interface)
  - [Containerização](#containerização)
- [Endpoints da API utilizados](#endpoints-da-api-utilizados)
- [Como adicionar uma nova tela](#como-adicionar-uma-nova-tela)
- [Solução de problemas](#solução-de-problemas)
- [Limitações conhecidas](#limitações-conhecidas)

---

## Funcionalidades

O acesso é **restrito a administradores** (`is_admin = TRUE` e conta ativa). Clientes e prestadores usam só o app mobile.

| Área | Rota | O que permite fazer |
|------|------|---------------------|
| **Dashboard** | `/` | KPIs da plataforma: usuários ativos, ordens de serviço no mês, volume financeiro no mês, taxa de conclusão, disputas abertas, KYC, saques e denúncias pendentes, além de uma lista de pendências (inclui reembolsos que precisam de ação manual) |
| **Usuários** | `/admin/users` | Listar e filtrar usuários; buscar por nome, e-mail, CPF ou telefone; ativar/desativar contas com motivo (desativar derruba as sessões); exportar CSV |
| **Verificações (KYC)** | `/admin/kyc` | Fila de verificações de identidade pendentes; ver documento e selfie; aprovar ou recusar com motivo |
| **Certificados** | `/admin/certificados` | Fila dos certificados de serviço enviados pelos prestadores por categoria; ver o arquivo (imagem ou PDF), aprovar (dá o selo da categoria) ou recusar com motivo; filtrar por status e por prestador |
| **Disputas** | `/admin/disputes` | Mediar conflitos entre cliente e prestador, definindo o percentual de cada parte e para onde vai o reembolso do cliente (meio de pagamento ou carteira Workin). A API movimenta o dinheiro na hora |
| **Saques** | `/admin/withdrawals` | Fluxo em etapas: **aprovar** (com justificativa) → **concluir** depois da transferência (com o código) ou **recusar** a qualquer momento (o valor volta para a carteira) |
| **Solicitações** | `/admin/requests` | Acompanhar e cancelar solicitações de serviço |
| **Ordens de Serviço** | `/admin/orders` | Acompanhar as ordens de serviço e seus status |
| **Avaliações** | `/admin/avaliacoes` | Ver as avaliações da plataforma, filtrando por sentido (cliente → prestador ou prestador → cliente) e por nota máxima |
| **Portfólio** | `/admin/portfolio` | Buscar um prestador, ver as fotos e vídeos do portfólio dele e remover mídias impróprias, com motivo obrigatório |
| **Carteiras** | `/admin/carteiras` | Buscar um usuário e ver o saldo disponível, o valor retido e o extrato da carteira dele |
| **Transações** | `/admin/transactions` | Histórico financeiro com filtros; exportar CSV |
| **Categorias** | `/admin/categories` | Criar, renomear e desativar categorias de serviço (a API lista só as ativas e não tem rota para reativar) |
| **Auditoria** | `/admin/auditoria` | Histórico das ações administrativas (quem fez o quê e quando) |
| **Notificações** | `/notificacoes` | Central de notificações, com contador de não lidas no sino da barra superior |
| **Perfil** | `/perfil` | Editar os dados do próprio administrador e trocar a senha |

Recursos gerais:

- Login com **recuperação de senha** (código enviado por e-mail)
- **Tema claro e escuro**, que segue o sistema por padrão e guarda a escolha no navegador
- A sessão **continua após recarregar a página** (F5)
- Layout responsivo com menu lateral recolhível
- Mensagens de erro em português, traduzidas a partir das respostas da API

---

## Tecnologias

| Camada | Tecnologia |
|--------|------------|
| Linguagem / runtime | C# · .NET 9 |
| Frontend | Blazor Server (renderização interativa no servidor via SignalR/WebSocket) |
| Componentes de UI | [MudBlazor 9.4](https://mudblazor.com/) (Material Design) |
| HTTP | `IHttpClientFactory` + `HttpClient` tipado |
| Autenticação | JWT (access + refresh token) emitido pela API, `AuthenticationStateProvider` customizado, `ProtectedSessionStorage` |
| Backend consumido | API REST em FastAPI (Python) com PostgreSQL/Supabase. **Fica em outro repositório** |
| Deploy | Docker (build multi-stage) + Docker Compose, atrás de Nginx |

---

## Como rodar

### Opção A: Docker (recomendado)

Não precisa instalar .NET, só o [Docker](https://docs.docker.com/get-docker/).

```bash
git clone https://github.com/Workin-Software-Group/gestor_docker.git
cd gestor_docker
docker compose up -d --build
```

Abra **http://localhost:8080**.

Por padrão o painel usa a API de produção (`https://api.appworkin.com.br/api/v1`). Para apontar para outra API, crie um arquivo `.env` na raiz:

```env
# URL da API vista de DENTRO do container
WORKIN_API_URL=http://host.docker.internal:8000/api/v1
```

Comandos úteis:

```bash
docker logs -f workin_gestor      # acompanhar os logs
docker compose down               # parar
git pull && docker compose up -d --build   # atualizar para a versão mais nova
```

### Opção B: .NET local (desenvolvimento)

Pré-requisito: [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

```bash
git clone https://github.com/Workin-Software-Group/gestor_docker.git
cd gestor_docker
dotnet restore
dotnet run --project src/WorkinGestor.Web
```

Abra **https://localhost:7099** (ou `http://localhost:5099`).

Se o navegador reclamar do certificado, rode uma vez:

```bash
dotnet dev-certs https --trust
```

Para usar uma API rodando na sua máquina, troque `WorkinApi:BaseUrl` em `src/WorkinGestor.Web/appsettings.Development.json` para `http://localhost:8000/api/v1`.

---

## Criando o primeiro administrador

A API não tem tela para criar administradores. A promoção é feita direto no banco:

1. **Cadastre um usuário** pelo app mobile ou pela API:
   ```bash
   curl -X POST https://api.appworkin.com.br/api/v1/auth/register \
     -H "Content-Type: application/json" \
     -d '{"nome":"Admin","email":"admin@exemplo.com","senha":"SenhaForte123!","tipo_usuario":"CLIENTE"}'
   ```
2. **Promova a admin**: no painel do Supabase, abra **SQL Editor → New query**, cole o conteúdo de [`scripts/promote-admin.sql`](scripts/promote-admin.sql), troque o e-mail e clique em **Run**.
3. **Entre no Gestor** com esse e-mail e senha.

Contas sem `is_admin` recebem a mensagem *"Esta conta não tem acesso ao painel administrativo"*.

---

## Guia de uso

**Entrar:** informe e-mail e senha na tela de login. Se esqueceu a senha, clique em *Esqueci minha senha*, informe o e-mail, digite o código recebido e defina uma nova senha.

**Navegar:** use o menu lateral. O ícone ☰ recolhe ou expande o menu. Na barra superior ficam o sino de notificações, a troca de tema (claro/escuro) e o menu do usuário (perfil e sair).

**Listas:** todas as telas de listagem têm filtros no topo e paginação no rodapé. Em *Usuários* e *Transações*, o botão **Exportar CSV** baixa os registros do filtro atual (até 2000 linhas).

**Fluxos principais:**

- **Aprovar um KYC:** *Verificações (KYC)* → abra a verificação → confira documento e selfie → **Aprovar** ou **Recusar** (informando o motivo).
- **Resolver uma disputa:** *Disputas* → **Resolver** → escolha a decisão, o percentual do cliente (se for dividir) e o destino do reembolso → confirme.
- **Processar um saque:** *Saques* → **Aprovar** (informe a justificativa) → faça a transferência → **Concluir** (informe o código da transferência). Para não pagar, use **Recusar** e escolha *Cancelado* ou *Falhou*.
- **Desativar um usuário:** *Usuários* → busque o usuário → menu ⋮ → **Desativar conta** (o motivo é opcional e vai para a auditoria).
- **Cancelar uma solicitação:** *Solicitações* → menu ⋮ → **Cancelar solicitação** → informe o motivo (obrigatório).
- **Consultar uma carteira:** *Carteiras* → busque o usuário → clique na linha para abrir saldo e extrato.
- **Remover uma mídia do portfólio:** *Portfólio* → busque o prestador → clique na linha para abrir a galeria → ícone de lixeira na mídia → informe o motivo (obrigatório).
- **Gerenciar categorias:** *Categorias* → **Criar categoria**, ou renomeie e desative as existentes.

Toda ação administrativa fica registrada em **Auditoria**.

**Sair:** menu do usuário → *Sair*. O refresh token também é invalidado na API.

---

## Configuração

Arquivo `src/WorkinGestor.Web/appsettings.json`:

```json
{
  "WorkinApi": {
    "BaseUrl": "https://api.appworkin.com.br/api/v1",
    "TimeoutSeconds": 30
  }
}
```

| Chave | Descrição | Variável de ambiente equivalente |
|-------|-----------|----------------------------------|
| `WorkinApi:BaseUrl` | URL base da API (com `/api/v1`) | `WorkinApi__BaseUrl` (no Compose: `WORKIN_API_URL`) |
| `WorkinApi:KycBaseUrl` | *(Opcional)* URL de outra API usada só nas rotas de KYC. Se ficar vazia, usa a `BaseUrl` | `WorkinApi__KycBaseUrl` |
| `WorkinApi:TimeoutSeconds` | Timeout das chamadas HTTP | `WorkinApi__TimeoutSeconds` |

Em produção, configure por variável de ambiente ou por um `appsettings.Production.json`, que está no `.gitignore`. Não faça commit de segredos.

---

## Deploy em servidor (Nginx + HTTPS)

O Blazor Server mantém uma conexão **WebSocket** aberta com o navegador. Se o proxy reverso não repassar o WebSocket, a página até abre, mas os botões não respondem. Exemplo de configuração do Nginx:

```nginx
server {
    listen 443 ssl;
    server_name gestor.seu-dominio.com.br;
    # ssl_certificate / ssl_certificate_key ...

    location / {
        proxy_pass http://127.0.0.1:8080;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection "upgrade";
        proxy_set_header Host $host;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_read_timeout 1h;
    }
}
```

- Se houver **mais de uma instância** do painel, use sticky session (`ip_hash` no upstream).
- **Não apague o volume `gestor_keys`**. Ele guarda as chaves de criptografia da sessão, e sem ele todos os usuários são deslogados a cada deploy.
- O aviso `Failed to determine the https port for redirect` no log é esperado, porque o HTTPS fica no Nginx.

Mais detalhes em [`LEIA-ME.md`](LEIA-ME.md).

---

## Como foi feito

### Arquitetura em 3 camadas

A solução (`WorkinGestor.sln`) é dividida em três projetos, cada um com uma responsabilidade:

```
┌──────────────────────────┐
│   WorkinGestor.Web       │  UI: páginas Razor, layout, componentes, tema
│   (Blazor Server)        │  Conhece só as INTERFACES da Application
└────────────┬─────────────┘
             │ depende de
┌────────────▼─────────────┐
│ WorkinGestor.Application │  Contratos: interfaces de serviço + DTOs
│                          │  Não conhece HTTP nem Blazor
└────────────▲─────────────┘
             │ implementa
┌────────────┴─────────────┐
│WorkinGestor.Infrastructure│ HttpClient da API, autenticação, armazenamento
│                          │  do token, serviços concretos
└──────────────────────────┘
```

A UI nunca usa uma implementação concreta diretamente. A ligação entre interface e implementação acontece em um só lugar, o `Infrastructure/DependencyInjection.cs`. Com isso dá para trocar a fonte de dados (por exemplo, usar serviços falsos em testes) sem mexer nas telas, e cada área de negócio (Usuários, KYC, Disputas, Saques...) fica com uma pasta espelhada em `Application` e em `Infrastructure`.

### Estrutura de pastas

```
gestor_docker/
├── Dockerfile                    # Build multi-stage (SDK → runtime ASP.NET)
├── docker-compose.yml            # Serviço "gestor" na porta 8080 + volume de chaves
├── WorkinGestor.sln
├── scripts/
│   └── promote-admin.sql         # Promove um usuário a administrador
└── src/
    ├── WorkinGestor.Application/ # Contratos e DTOs
    │   ├── Common/               # ApiResponse, ApiError, ApiException, PagedResult
    │   ├── Auth/  Users/  Kyc/  Disputes/  Withdrawals/  Requests/
    │   ├── Orders/  Reviews/  Wallets/  Transactions/  Categories/
    │   └── AuditLog/  Notifications/  Profile/  Metrics/
    ├── WorkinGestor.Infrastructure/
    │   ├── Api/                  # WorkinApiClient + conversores JSON
    │   ├── Auth/                 # AuthService, WorkinAuthStateProvider, token storage
    │   ├── <Área>/               # Uma implementação de serviço por área
    │   └── DependencyInjection.cs
    └── WorkinGestor.Web/
        ├── Program.cs            # Composição da aplicação
        ├── WorkinTheme.cs        # Paleta e tipografia (claro/escuro)
        ├── Components/
        │   ├── Layout/           # MainLayout, LoginLayout, NavMenu
        │   ├── Pages/            # Login, Dashboard, Perfil, Notificações
        │   │   └── Admin/        # Uma página por área administrativa
        │   └── *.razor           # Componentes reutilizáveis (KpiCard, diálogos,
        │                         #   PaginationBar, EmptyState, Stars, ...)
        └── wwwroot/
            ├── app.css
            └── js/               # theme.js, download.js (CSV), login.js
```

### Autenticação

```
Login.razor ──POST /auth/login──▶ API ──▶ { access_token, refresh_token, user }
     │
     ▼
WorkinAuthStateProvider.SignInAsync()
     1. Sonda GET /admin/metrics com o token novo
          200 → é admin, continua
          401/403 → descarta o token e mostra "sem acesso"
     2. Salva tokens + usuário no ProtectedSessionStorage
     3. Monta o ClaimsPrincipal (role "Admin") e notifica a UI
     │
     ▼
Toda chamada seguinte: WorkinApiClient adiciona "Authorization: Bearer <token>"
```

Decisões tomadas:

- **Por que sondar `/admin/metrics`?** O login usa o mesmo endpoint do app mobile, e a resposta não diz se o usuário é admin. Quem barra os não-admins são as rotas `/admin/*`, que respondem 403. A sondagem descobre o perfil sem precisar alterar a API, que também atende o app.
- **Onde o token fica guardado?** No `ProtectedSessionStorage`: os dados são criptografados no servidor (ASP.NET Data Protection) antes de irem para o `sessionStorage` do navegador. A sessão continua após F5 e termina quando a aba é fechada.
- **Token expirado ou revogado:** quando qualquer chamada recebe 401/403, o `WorkinApiClient` dispara o evento `OnUnauthorized`. O `MainLayout` escuta esse evento, encerra a sessão local e manda o usuário de volta para o login, sem que cada tela precise tratar esse erro.

### Comunicação com a API

O `WorkinApiClient` (`Infrastructure/Api/WorkinApiClient.cs`) centraliza todo o HTTP:

- Abre o envelope de sucesso da API, `{ "data": ..., "meta": ... }`.
- Entende **os dois formatos de erro** que a API devolve, `{"error": {...}}` e `{"detail": ...}` (objeto, texto ou lista de validação do Pydantic), e converte qualquer um deles em uma `ApiException` tipada com mensagem amigável.
- Usa conversores JSON próprios para datas em UTC e para números que às vezes chegam como texto.

A inconsistência de formatos foi tratada **do lado do Gestor**, e não na API, porque mudar o contrato de erro poderia quebrar o app mobile.

### Paginação por cursor

As listagens usam `?cursor=<criado_em do último item>&limit=N`, e não `?page=N`. Na paginação por offset, novos registros inseridos entre uma página e outra fazem itens se repetirem ou sumirem. Com o cursor, cada página continua exatamente de onde a anterior parou. O tipo `PagedResult<T>` e o componente `PaginationBar` implementam isso nas telas.

### Interface

- **MudBlazor** fornece os componentes Material Design: tabelas, diálogos, chips, snackbars e o drawer.
- **`WorkinTheme.cs`** define as cores da marca Workin para os temas claro e escuro. A preferência fica salva no `localStorage` (`wwwroot/js/theme.js`).
- **Componentes reutilizáveis** padronizam as telas: `PageHeader`, `KpiCard`, `EmptyState`, `PaginationBar`, `ConfirmDialog`, `OrderStatusChip`, `RelativeTime`, `Stars`, `CopyableText`.
- **Exportação CSV:** `CsvExport.cs` monta o arquivo no servidor e o `download.js` dispara o download no navegador, porque o Blazor Server não acessa o sistema de arquivos do cliente.

### Containerização

O `Dockerfile` usa **build multi-stage**:

1. Na imagem `dotnet/sdk:9.0`, copia primeiro só os `.csproj` e roda `dotnet restore`. Essa camada fica em cache e só é refeita quando as dependências mudam. Depois copia o código e roda `dotnet publish -c Release`.
2. Na imagem `dotnet/aspnet:9.0`, bem menor e sem SDK, copia apenas o resultado publicado, roda como **usuário não-root** (`app`) e expõe a porta 8080.

O `docker-compose.yml` define a URL da API por variável de ambiente e monta o volume `gestor_keys`, para que as chaves de sessão sobrevivam a reinícios e deploys.

Para mais detalhes sobre as decisões de projeto, veja [`ARQUITETURA.md`](ARQUITETURA.md).

---

## Endpoints da API utilizados

| Área | Endpoints |
|------|-----------|
| Autenticação | `POST auth/login` · `auth/refresh` · `auth/logout` · `auth/forgot-password` · `auth/verify-reset-code` · `auth/reset-password` |
| Perfil | `GET/PUT users/me` · `PATCH users/me/password` |
| Dashboard | `GET admin/metrics` |
| Usuários | `GET admin/users?q=` · `PATCH admin/users/{id}/activate` |
| KYC | `GET admin/kyc?status=PENDENTE` · `GET kyc/{id}` · `PATCH kyc/{id}/approve` · `PATCH kyc/{id}/reject` |
| Certificados | `GET admin/certificados?status=&prestador_id=` · `GET admin/certificados/{id}` · `PATCH admin/certificados/{id}/approve` · `/reject` |
| Disputas | `GET admin/disputes` · `PATCH disputes/{id}/resolve` |
| Saques | `GET admin/withdrawals` · `PATCH admin/withdrawals/{id}/approve` · `/complete` · `/reject` |
| Solicitações | `GET admin/requests` · `PATCH admin/requests/{id}/cancel` |
| Ordens | `GET admin/orders` |
| Avaliações | `GET admin/reviews` |
| Portfólio | `GET providers?q=` · `GET portfolio/{prestador_id}` · `DELETE admin/portfolio/{midia_id}?motivo=` |
| Carteiras | `GET admin/wallets/{usuario_id}` (saldo + extrato paginado) |
| Transações | `GET admin/transactions` |
| Categorias | `GET/POST categories` · `PUT/DELETE categories/{id}` |
| Auditoria | `GET admin/audit-logs` |
| Notificações | `GET notifications` · `PATCH notifications/{id}/read` · `PATCH notifications/read-all` · `DELETE notifications/{id}` |

---

## Como adicionar uma nova tela

1. **DTO** em `Application/<Área>/`, espelhando o JSON da API.
2. **Interface** do serviço em `Application/<Área>/I<Área>Service.cs`.
3. **Implementação** em `Infrastructure/<Área>/`, usando o `WorkinApiClient`.
4. **Registro** no `Infrastructure/DependencyInjection.cs`.
5. **Página** em `Web/Components/Pages/Admin/<Área>.razor` com `@page "/admin/..."`, mais o link no `NavMenu.razor`.

Exemplo:

```csharp
// Application/Exemplo/IExemploService.cs
public interface IExemploService
{
    Task<PagedResult<ExemploItem>> ListAsync(string? cursor, CancellationToken ct = default);
}

// Infrastructure/Exemplo/ExemploService.cs
internal sealed class ExemploService(WorkinApiClient api) : IExemploService
{
    public Task<PagedResult<ExemploItem>> ListAsync(string? cursor, CancellationToken ct = default)
        => api.GetPagedAsync<ExemploItem>($"admin/exemplos?limit=20&cursor={cursor}", ct);
}
```

Para uma tela de listagem, use `Admin/Users.razor` como referência (filtros, paginação por cursor e CSV).

---

## Solução de problemas

| Sintoma | Causa provável / solução |
|---------|--------------------------|
| "Não foi possível conectar à API" | A API está fora do ar ou a `BaseUrl` está errada. Confira `WORKIN_API_URL` / `appsettings.json`. No Docker, `localhost` aponta para o próprio container: use `host.docker.internal`. |
| "Esta conta não tem acesso ao painel administrativo" | O usuário não tem `is_admin = TRUE`. Rode `scripts/promote-admin.sql`. |
| A página abre, mas os botões não respondem | O WebSocket está sendo bloqueado pelo proxy. Veja a configuração do Nginx acima. |
| Todos são deslogados após cada deploy | O volume `gestor_keys` não está montado ou foi apagado. |
| Erro de certificado em `https://localhost:7099` | Rode `dotnet dev-certs https --trust`. |
| Componentes sem estilo | Confira se `App.razor` carrega `MudBlazor.min.css` e `MudBlazor.min.js`. |

---

## Limitações conhecidas

- Não há testes automatizados nem pipeline de CI. O build e a verificação são feitos manualmente.
- A detecção de administrador depende da sondagem de `/admin/metrics`, porque a API ainda não retorna `is_admin` no login.
- A exportação CSV é limitada a 2000 linhas por arquivo, para evitar respostas grandes demais.
- A fila de KYC usa `GET admin/kyc?status=PENDENTE` em vez de `GET admin/kyc/pending`: a segunda gera um link assinado para cada arquivo e derruba a fila inteira se um único arquivo falhar no Storage.
- Várias listagens da API atual devolvem só IDs (sem nome do usuário ou código da OS); nesses casos o Gestor busca o nome à parte (`GET admin/users/{id}` ou `GET providers/{id}`, com cache na sessão) e mostra o nome; o ID fica no tooltip e é copiado ao clicar. Se o nome não vier, mostra o ID.
- Ainda não há telas para os endpoints administrativos novos da API: denúncias, chat sinalizado, pagamentos do Mercado Pago, ajuste manual de carteira, detalhe e ações de OS, envio de avisos etc.
