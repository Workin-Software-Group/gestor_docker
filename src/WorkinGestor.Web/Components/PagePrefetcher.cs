using Microsoft.Extensions.Logging;
using WorkinGestor.Application.AuditLog;
using WorkinGestor.Application.Categories;
using WorkinGestor.Application.Common;
using WorkinGestor.Application.Disputes;
using WorkinGestor.Application.Kyc;
using WorkinGestor.Application.Orders;
using WorkinGestor.Application.Payments;
using WorkinGestor.Application.Portfolio;
using WorkinGestor.Application.Reports;
using WorkinGestor.Application.Requests;
using WorkinGestor.Application.Reviews;
using WorkinGestor.Application.Transactions;
using WorkinGestor.Application.Users;
using WorkinGestor.Application.Withdrawals;

namespace WorkinGestor.Web.Components;

/// <summary>
/// Logo depois do login, busca em segundo plano a primeira página de cada tela e guarda no
/// <see cref="PageStateCache"/> — assim a primeira visita a qualquer tela já abre pronta, como o
/// Dashboard. As chaves e os filtros são os mesmos que cada página usa ao abrir sem filtro.
/// </summary>
public sealed class PagePrefetcher
{
    private const int Limit = 10;

    private readonly PageStateCache _cache;
    private readonly IUserAdminService _users;
    private readonly IKycService _kyc;
    private readonly IDisputeService _disputes;
    private readonly IReportService _reports;
    private readonly IWithdrawalService _withdrawals;
    private readonly IRequestAdminService _requests;
    private readonly IOrderAdminService _orders;
    private readonly IPaymentAdminService _payments;
    private readonly IReviewAdminService _reviews;
    private readonly IPortfolioAdminService _portfolio;
    private readonly ITransactionAdminService _transactions;
    private readonly ICategoryService _categories;
    private readonly IAuditLogService _auditLog;
    private readonly ILogger<PagePrefetcher> _logger;
    private bool _started;

    public PagePrefetcher(
        PageStateCache cache,
        IUserAdminService users,
        IKycService kyc,
        IDisputeService disputes,
        IReportService reports,
        IWithdrawalService withdrawals,
        IRequestAdminService requests,
        IOrderAdminService orders,
        IPaymentAdminService payments,
        IReviewAdminService reviews,
        IPortfolioAdminService portfolio,
        ITransactionAdminService transactions,
        ICategoryService categories,
        IAuditLogService auditLog,
        ILogger<PagePrefetcher> logger)
    {
        _cache = cache;
        _users = users;
        _kyc = kyc;
        _disputes = disputes;
        _reports = reports;
        _withdrawals = withdrawals;
        _requests = requests;
        _orders = orders;
        _payments = payments;
        _reviews = reviews;
        _portfolio = portfolio;
        _transactions = transactions;
        _categories = categories;
        _auditLog = auditLog;
        _logger = logger;
    }

    /// <summary>Roda uma vez por sessão; falhas são ignoradas (a tela busca sozinha ao abrir).</summary>
    public async Task StartAsync()
    {
        if (_started) return;
        _started = true;
        var generation = _generation;

        // Um por vez, em ordem de uso: em paralelo, a rajada fazia a API responder 500 e ainda
        // ocupava todas as vagas do limitador (ApiSession.Throttle), deixando a tela que o admin
        // acabou de abrir esperando na fila.
        var steps = new Func<Task>[]
        {
            UsersAndWalletsAsync,
            () => ListAsync("kyc", new KycListFilter { Limit = Limit }, _kyc.ListPendingAsync),
            () => ListAsync("withdrawals", new WithdrawalListFilter { Limit = Limit }, _withdrawals.ListAsync),
            () => ListAsync("reports", new ReportListFilter { Limit = Limit }, _reports.ListAsync),
            () => ListAsync("disputes", new DisputeListFilter { Limit = Limit }, _disputes.ListAsync),
            () => ListAsync("orders", new OrderListFilter { Limit = Limit }, _orders.ListAsync),
            () => ListAsync("payments", new PaymentListFilter { Limit = Limit }, _payments.ListAsync),
            () => ListAsync("requests", new RequestListFilter { Limit = Limit }, _requests.ListAsync),
            () => ListAsync("transactions", new TransactionListFilter { Limit = Limit }, _transactions.ListAsync),
            () => ListAsync("reviews", new ReviewListFilter { Limit = Limit }, _reviews.ListAsync),
            () => ListAsync("portfolio", new PortfolioProviderFilter { Limit = Limit }, _portfolio.ListProvidersAsync),
            () => ListAsync("auditlog", new AuditLogFilter { Limit = Limit }, _auditLog.ListAsync),
            CategoriesAsync,
        };
        foreach (var step in steps)
        {
            if (generation != _generation) return;   // logout no meio: para de buscar
            await step();
        }
    }

    private async Task ListAsync<TItem, TFilter>(
        string key, TFilter filter, Func<TFilter, CancellationToken, Task<PagedResult<TItem>>> load)
    {
        var generation = _generation;
        try
        {
            var page = await load(filter, CancellationToken.None);
            if (generation != _generation) return;
            Store(key, filter, page);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Pré-carregamento de {Key} falhou", key);
        }
    }

    // Usuários e Carteiras abrem com a mesma consulta: uma chamada só, duas entradas no cache.
    private async Task UsersAndWalletsAsync()
    {
        var generation = _generation;
        try
        {
            var page = await _users.ListAsync(new UsuarioListFilter { Limit = Limit });
            if (generation != _generation) return;
            Store("users", new UsuarioListFilter { Limit = Limit }, page);
            Store("wallets", new UsuarioListFilter { Limit = Limit }, page);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Pré-carregamento de usuários falhou");
        }
    }

    private async Task CategoriesAsync()
    {
        var generation = _generation;
        try
        {
            var list = (await _categories.ListAllAsync()).ToList();
            if (generation == _generation && !_cache.TryGet<List<CategoryItem>>("categories", out _)) _cache.Set("categories", list);
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "Pré-carregamento de categorias falhou");
        }
    }

    /// <summary>Permite pré-carregar de novo no próximo login (mesmo circuito).</summary>
    /// Também invalida cargas ainda em voo: se terminarem depois do logout, não gravam no cache
    /// os dados da sessão anterior (o próximo admin na mesma aba veria dados de outra conta).
    public void Reset()
    {
        _started = false;
        _generation++;
    }

    private int _generation;

    // Se a página já foi aberta e guardou o próprio estado (que pode ter filtro), não sobrescreve.
    private void Store<TItem, TFilter>(string key, TFilter filter, PagedResult<TItem> page)
    {
        if (_cache.TryGet<ListSnapshot<TItem, TFilter>>(key, out _)) return;
        _cache.Set(key, new ListSnapshot<TItem, TFilter>(
            filter, page.Items.ToList(), page.HasMore, page.NextCursor, 0, new Stack<string?>()));
    }
}
