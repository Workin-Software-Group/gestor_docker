# Workin Gestor

Painel web administrativo da plataforma **Workin** — feito em Blazor Server (.NET 9) consumindo a API FastAPI já existente.

Atende dois perfis: **administradores** da plataforma e **prestadores** de serviço.

---

## Stack

| Camada | Tecnologia |
|--------|------------|
| Frontend | Blazor Server (.NET 9) |
| UI | MudBlazor 9.4 (Material Design) |
| HTTP | `IHttpClientFactory` + `DelegatingHandler` para Bearer JWT |
| Auth | `AuthenticationStateProvider` custom + `ProtectedSessionStorage` |
| Backend | API FastAPI (repo `api_backend` — não incluído aqui) |

---

## Estrutura do projeto

```
WorkinGestor/
├── WorkinGestor.sln
├── scripts/
│   └── promote-admin.sql              # Rode no Supabase pra virar admin
├── src/
│   ├── WorkinGestor.Web/              # Blazor Server (UI)
│   │   ├── Program.cs
│   │   ├── appsettings.json           # Configuração da URL da API
│   │   ├── Components/
│   │   │   ├── App.razor              # HTML raiz + MudBlazor scripts
│   │   │   ├── Routes.razor           # Router com AuthorizeRouteView
│   │   │   ├── KpiCard.razor          # Cartão reutilizável de métrica
│   │   │   ├── Layout/
│   │   │   │   ├── MainLayout.razor   # Drawer + AppBar + restauração de sessão
│   │   │   │   ├── LoginLayout.razor  # Layout limpo da tela de login
│   │   │   │   ├── NavMenu.razor      # Menu lateral baseado em role
│   │   │   │   └── RedirectToLogin.razor
│   │   │   └── Pages/
│   │   │       ├── Login.razor        # Tela de login (funcional)
│   │   │       ├── Index.razor        # Dispatcher por role
│   │   │       ├── Error.razor
│   │   │       ├── Admin/             # Dashboard + 7 placeholders
│   │   │       └── Provider/          # Dashboard + 7 placeholders
│   │   └── wwwroot/app.css
│   ├── WorkinGestor.Application/      # Contratos e DTOs (sem dependência de UI)
│   │   ├── Common/                    # ApiResponse, ApiError, ApiException, PagedResult
│   │   ├── Auth/                      # DTOs e IAuthService
│   │   └── Metrics/                   # DashboardMetrics e IMetricsService
│   └── WorkinGestor.Infrastructure/   # Implementações concretas
│       ├── Api/
│       │   ├── WorkinApiClient.cs            # HttpClient tipado (entende o envelope { data, meta })
│       │   ├── WorkinAuthorizationHandler.cs # Injeta Bearer token automaticamente
│       │   └── WorkinApiOptions.cs
│       ├── Auth/
│       │   ├── AuthService.cs                # Implementa IAuthService
│       │   ├── ITokenStorage.cs
│       │   ├── ProtectedSessionTokenStorage.cs
│       │   └── WorkinAuthStateProvider.cs    # Orquestra login + probe de admin
│       ├── Metrics/MetricsService.cs
│       └── DependencyInjection.cs            # Cabeamento de tudo
```

**Por que 3 projetos?**
- `Application` contém só contratos e DTOs — não conhece nem HTTP nem Blazor.
- `Infrastructure` implementa os contratos (HttpClient, AuthStateProvider, storage).
- `Web` é apenas UI e composição.

Isso facilita testes futuros, troca de fonte de dados e mantém a UI desacoplada.

---

## Como rodar

### 1) Pré-requisitos

- **.NET 9 SDK**: <https://dotnet.microsoft.com/download/dotnet/9.0>
- **A API FastAPI rodando** localmente em `http://localhost:8000`
  - Na pasta `api_backend`: `docker compose -f docker-compose.dev.yml up --build`
  - Confirme que `http://localhost:8000/docs` abre.

### 2) Restaurar e rodar

```bash
cd WorkinGestor
dotnet restore
dotnet run --project src/WorkinGestor.Web
```

Abra `https://localhost:5001` (ou a URL exibida no console).

### 3) Criar o primeiro admin

O backend só permite virar admin via banco — fluxo recomendado:

1. **Cadastre um usuário** pelo app mobile **ou** via curl direto na API:
   ```bash
   curl -X POST http://localhost:8000/api/v1/auth/register \
     -H "Content-Type: application/json" \
     -d '{"nome":"Admin","email":"admin@workin.com","senha":"Admin123!","tipo_usuario":"CLIENTE"}'
   ```

2. **Promova a admin** no Supabase: abra `SQL Editor` no dashboard, cole o conteúdo de
   `scripts/promote-admin.sql`, troque o e-mail e clique em **Run**.

3. **Faça login no Gestor** com esse e-mail/senha — você verá o dashboard administrativo.

### 4) Testar perfil de prestador

Cadastre outro usuário com `"tipo_usuario": "PRESTADOR"` (ou `"AMBOS"`). Não precisa virar admin —
ao logar no Gestor, o menu mostrará as opções de prestador.

---

## Configuração

A URL da API fica em `src/WorkinGestor.Web/appsettings.json`:

```json
{
  "WorkinApi": {
    "BaseUrl": "https://api.appworkin.com.br/api/v1",
    "TimeoutSeconds": 30
  }
}
```

Pra usar uma API local, troque por `http://localhost:8000/api/v1` (no Docker, defina
`WORKIN_API_URL`).

Pra produção, sobrescreva criando `appsettings.Production.json` (já está no `.gitignore`).

---

## Como funciona a autenticação

```
┌─────────────┐    POST /auth/login        ┌──────────────┐
│ Login.razor │ ─────────────────────────▶ │  FastAPI     │
└─────────────┘                            └──────┬───────┘
       │                                          │
       │  LoginResponse                           │
       │   { access_token, refresh_token, user }  │
       │                                          │
       ▼                                          │
┌─────────────────────────────┐                   │
│ WorkinAuthStateProvider     │                   │
│  .SignInAsync()             │                   │
│                             │                   │
│  1. Salva no token storage  │                   │
│  2. GET /admin/metrics ─────┼──────────────────▶│  200 → admin
│     (sonda permissão)       │◀──────────────────│  403 → prestador
│  3. Monta ClaimsPrincipal   │                   │
│  4. NotifyStateChanged      │                   │
└─────────────────────────────┘                   │
       │                                          │
       ▼                                          │
   Toda chamada subsequente:                      │
   ┌─────────────────────────────┐                │
   │ WorkinAuthorizationHandler  │                │
   │  lê token do storage        │                │
   │  → "Authorization: Bearer"  │ ──────────────▶│
   └─────────────────────────────┘                │
```

**Sessão persistente?** Usamos `ProtectedSessionStorage`: criptografado no servidor via Data
Protection, persistido no `sessionStorage` do navegador (some quando a aba fecha). Após F5,
a sessão é restaurada — você não precisa logar de novo.

**E o is_admin?** A API atual não retorna esse campo em `/auth/login` nem em `/users/me`.
Por enquanto, sondamos `/admin/metrics` após login (200 → admin, 403 → prestador). É uma
chamada HTTP extra mas funciona sem alterar o backend.

> **Melhoria sugerida pra API**: incluir `is_admin` em `_user_dict()` (em `routers/users.py`) e
> no retorno do login (em `routers/auth.py`). Dois `is_admin: user.is_admin` resolvem.

---

## O que está pronto

✅ Estrutura de 3 projetos (Web / Application / Infrastructure)
✅ Login funcional com tratamento de erro e validação
✅ Logout (invalida o refresh token na API)
✅ Restauração de sessão após F5
✅ Layout responsivo com MudBlazor (AppBar + Drawer mini + tema Workin)
✅ Menu lateral dinâmico por role (Admin / Prestador / ambos)
✅ Dashboard admin consumindo `/admin/metrics` (KPIs reais)
✅ Dashboard prestador (placeholder de boas-vindas)
✅ Placeholders pras 14 áreas com endpoint e próximo passo documentados
✅ Pipeline HTTP completo (handler de Bearer + envelope `{data, meta}` + `ApiException` tipada)
✅ Paginação cursor-based suportada (`PagedResult<T>`)
✅ Detecção automática de admin via `/admin/metrics`

## Roadmap das próximas sprints

| Sprint | Conteúdo |
|--------|----------|
| **2 — Gestão de usuários** | Tabela admin de usuários com filtros, paginação e ativação/desativação |
| **3 — KYC** | Listar verificações pendentes, visualizar documento+selfie, aprovar/recusar |
| **4 — Financeiro** | Saques pendentes, transações, conciliação |
| **5 — Disputas** | Mediar disputas com slider de % cliente/prestador |
| **6 — Categorias e Ordens** | CRUD de categorias, monitoramento de OS |
| **7 — Áreas do prestador** | Serviços, agenda, propostas, ordens, portfólio, avaliações, carteira |
| **8 — Polimento** | Notificações em tempo real, exportação CSV, gráficos no dashboard |

---

## Padrão pra implementar uma nova tela

1. Criar DTO em `Application/<área>/` espelhando a resposta da API.
2. Criar interface de serviço (ex.: `IUserAdminService`).
3. Implementar em `Infrastructure/<área>/` usando `WorkinApiClient`.
4. Registrar no `DependencyInjection.cs`.
5. Substituir o `<Área>.razor` placeholder pela tela real.

**Exemplo: listar usuários admin**

```csharp
// 1. DTO
public sealed class UsuarioListItem { ... }

// 2. Interface
public interface IUserAdminService
{
    Task<PagedResult<UsuarioListItem>> ListAsync(string? tipo, bool? ativo, string? cursor, CancellationToken ct);
    Task ActivateAsync(string userId, bool ativo, CancellationToken ct);
}

// 3. Implementação
internal sealed class UserAdminService(WorkinApiClient api) : IUserAdminService
{
    public Task<PagedResult<UsuarioListItem>> ListAsync(...)
        => api.GetPagedAsync<UsuarioListItem>($"/admin/users?{querystring}", ct);

    public Task ActivateAsync(string userId, bool ativo, CancellationToken ct)
        => api.PatchAsync<object>($"/admin/users/{userId}/activate", new { is_ativo = ativo }, ct);
}
```

---

## Troubleshooting

**"Não foi possível conectar à API"** → backend não está rodando. Suba o `docker-compose.dev.yml` do `api_backend`.

**Faço login e não vejo nada admin no menu** → o usuário não tem `is_admin = TRUE` no banco. Rode `scripts/promote-admin.sql`.

**Erro de SSL no `https://localhost:5001`** → rode `dotnet dev-certs https --trust` uma vez.

**MudBlazor não estiliza** → confira que `App.razor` tem as tags `<link href=".../MudBlazor.min.css">` e `<script src=".../MudBlazor.min.js">` (já incluídas).
