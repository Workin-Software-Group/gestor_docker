using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.Categories;
using WorkinGestor.Application.Disputes;
using WorkinGestor.Application.Kyc;
using WorkinGestor.Application.Metrics;
using WorkinGestor.Application.Notifications;
using WorkinGestor.Application.Orders;
using WorkinGestor.Application.Portfolio;
using WorkinGestor.Application.Profile;
using WorkinGestor.Application.Proposals;
using WorkinGestor.Application.Providers;
using WorkinGestor.Application.Reviews;
using WorkinGestor.Application.Schedule;
using WorkinGestor.Application.Services;
using WorkinGestor.Application.Transactions;
using WorkinGestor.Application.Users;
using WorkinGestor.Application.Wallet;
using WorkinGestor.Application.Withdrawals;
using WorkinGestor.Infrastructure.Api;
using WorkinGestor.Infrastructure.Auth;
using WorkinGestor.Infrastructure.Categories;
using WorkinGestor.Infrastructure.Disputes;
using WorkinGestor.Infrastructure.Kyc;
using WorkinGestor.Infrastructure.Metrics;
using WorkinGestor.Infrastructure.Notifications;
using WorkinGestor.Infrastructure.Orders;
using WorkinGestor.Infrastructure.Portfolio;
using WorkinGestor.Infrastructure.Profile;
using WorkinGestor.Infrastructure.Proposals;
using WorkinGestor.Infrastructure.Providers;
using WorkinGestor.Infrastructure.Reviews;
using WorkinGestor.Infrastructure.Schedule;
using WorkinGestor.Infrastructure.Services;
using WorkinGestor.Infrastructure.Transactions;
using WorkinGestor.Infrastructure.Users;
using WorkinGestor.Infrastructure.Wallet;
using WorkinGestor.Infrastructure.Withdrawals;

namespace WorkinGestor.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registra HttpClient tipado, serviços, AuthenticationStateProvider e token storage.
    /// Chame de Program.cs após builder.Services.AddRazorComponents().
    /// </summary>
    public static IServiceCollection AddWorkinInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Opções da API (lê seção "WorkinApi" do appsettings.json)
        services.Configure<WorkinApiOptions>(configuration.GetSection(WorkinApiOptions.SectionName));

        // HttpClient tipado: o WorkinApiClient injeta Bearer token manualmente em cada request
        // (lendo do ITokenStorage no construtor), evitando problemas de timing/escopo do
        // HttpClientFactory que ocorriam com DelegatingHandler.
        services.AddHttpClient<WorkinApiClient>((sp, client) =>
        {
            var opts = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<WorkinApiOptions>>().Value;
            client.BaseAddress = new Uri(opts.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds);
        });

        // Storage de tokens (ProtectedSessionStorage)
        // Registramos o tipo concreto e forward da interface para a mesma instância (pattern canônico).
        services.AddScoped<ProtectedSessionTokenStorage>();
        services.AddScoped<ITokenStorage>(sp => sp.GetRequiredService<ProtectedSessionTokenStorage>());

        // Serviços de domínio
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IMetricsService, MetricsService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<IKycService, KycService>();
        services.AddScoped<IDisputeService, DisputeService>();
        services.AddScoped<IWithdrawalService, WithdrawalService>();
        services.AddScoped<IOrderAdminService, OrderAdminService>();
        services.AddScoped<ITransactionAdminService, TransactionAdminService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<INotificationService, NotificationService>();

        // Serviços da área do prestador
        services.AddScoped<IProviderProfileService, ProviderProfileService>();
        services.AddScoped<IProviderServicesService, ProviderServicesService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IProposalsService, ProposalsService>();
        services.AddScoped<IProviderOrdersService, ProviderOrdersService>();
        services.AddScoped<IPortfolioService, PortfolioService>();
        services.AddScoped<IReviewsService, ReviewsService>();
        services.AddScoped<IWalletService, WalletService>();

        // AuthenticationStateProvider customizado
        services.AddScoped<WorkinAuthStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<WorkinAuthStateProvider>());

        return services;
    }
}
