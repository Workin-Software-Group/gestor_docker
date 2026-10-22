using MudBlazor.Services;
using WorkinGestor.Infrastructure;
using WorkinGestor.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server com componentes interativos (sem prerender pra evitar problemas de auth no primeiro render)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// MudBlazor (Material Design components)
builder.Services.AddMudServices();

// CascadingAuthenticationState - fornece o estado de autenticação como CascadingValue
// para componentes AuthorizeView aninhados na árvore.
// (Não usamos o middleware de autorização do ASP.NET Core porque o JWT vive no client storage.)
builder.Services.AddCascadingAuthenticationState();

// Infraestrutura: HttpClient, IAuthService, ITokenStorage, WorkinAuthStateProvider
builder.Services.AddWorkinInfrastructure(builder.Configuration);

// Contador de notificações não lidas compartilhado entre o sino da AppBar e a tela de Notificações
builder.Services.AddScoped<UnreadNotificationsState>();

// Último estado de cada tela, para reabrir na hora em vez de recarregar do zero
builder.Services.AddScoped<PageStateCache>();
builder.Services.AddScoped<PagePrefetcher>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.UseStaticFiles();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
