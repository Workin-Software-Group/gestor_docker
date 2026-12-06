using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.AuditLog;
using WorkinGestor.Application.Categories;
using WorkinGestor.Application.Certificates;
using WorkinGestor.Application.Disputes;
using WorkinGestor.Application.Kyc;
using WorkinGestor.Application.Metrics;
using WorkinGestor.Application.Moderation;
using WorkinGestor.Application.Notifications;
using WorkinGestor.Application.Orders;
using WorkinGestor.Application.Payments;
using WorkinGestor.Application.Portfolio;
using WorkinGestor.Application.Profile;
using WorkinGestor.Application.Reports;
using WorkinGestor.Application.Requests;
using WorkinGestor.Application.Reviews;
using WorkinGestor.Application.Transactions;
using WorkinGestor.Application.Users;
using WorkinGestor.Application.Wallets;
using WorkinGestor.Application.Withdrawals;
using WorkinGestor.Infrastructure.Api;
using WorkinGestor.Infrastructure.AuditLog;
using WorkinGestor.Infrastructure.Auth;
using WorkinGestor.Infrastructure.Categories;
using WorkinGestor.Infrastructure.Certificates;
using WorkinGestor.Infrastructure.Disputes;
using WorkinGestor.Infrastructure.Kyc;
using WorkinGestor.Infrastructure.Metrics;
using WorkinGestor.Infrastructure.Moderation;
using WorkinGestor.Infrastructure.Notifications;
using WorkinGestor.Infrastructure.Orders;
using WorkinGestor.Infrastructure.Payments;
using WorkinGestor.Infrastructure.Portfolio;
using WorkinGestor.Infrastructure.Profile;
using WorkinGestor.Infrastructure.Reports;
using WorkinGestor.Infrastructure.Requests;
using WorkinGestor.Infrastructure.Reviews;
using WorkinGestor.Infrastructure.Transactions;
using WorkinGestor.Infrastructure.Users;
using WorkinGestor.Infrastructure.Wallets;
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

        // Estado da sessão com a API, único por circuito (o WorkinApiClient abaixo é transient).
        services.AddScoped<ApiSession>();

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
        // Concreto + interface na mesma instância: o login guarda nele as métricas da sondagem de admin.
        services.AddScoped<MetricsService>();
        services.AddScoped<IMetricsService>(sp => sp.GetRequiredService<MetricsService>());
        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<IPersonNameResolver, PersonNameResolver>();
        services.AddScoped<IKycService, KycService>();
        services.AddScoped<IDisputeService, DisputeService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IWithdrawalService, WithdrawalService>();
        services.AddScoped<IOrderAdminService, OrderAdminService>();
        services.AddScoped<ITransactionAdminService, TransactionAdminService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IRequestAdminService, RequestAdminService>();
        services.AddScoped<IReviewAdminService, ReviewAdminService>();
        services.AddScoped<IWalletAdminService, WalletAdminService>();
        services.AddScoped<IPortfolioAdminService, PortfolioAdminService>();
        services.AddScoped<IPaymentAdminService, PaymentAdminService>();
        services.AddScoped<IPhotoReviewService, PhotoReviewService>();
        services.AddScoped<ICertificateAdminService, CertificateAdminService>();

        // AuthenticationStateProvider customizado
        services.AddScoped(sp => new WorkinAuthStateProvider(
            sp.GetRequiredService<IAuthService>(),
            sp.GetRequiredService<ITokenStorage>(),
            sp.GetRequiredService<IKycService>(),
            sp.GetRequiredService<MetricsService>(),
            sp.GetRequiredService<ILogger<WorkinAuthStateProvider>>()));
        services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<WorkinAuthStateProvider>());

        return services;
    }
}
