using WorkinGestor.Application.Notifications;

namespace WorkinGestor.Web.Components;

/// <summary>
/// Contador de notificações não lidas compartilhado entre o sino da AppBar (MainLayout) e a
/// tela de Notificações. Scoped = um por circuito do Blazor Server, ou seja, por aba aberta.
/// Sem isso, marcar notificações como lidas na tela não atualizava o número no sino.
/// </summary>
public sealed class UnreadNotificationsState
{
    // Mesmo teto usado no badge: acima disso mostra "20+" em vez de contar tudo.
    public const int Cap = 20;

    private readonly INotificationService _service;

    public UnreadNotificationsState(INotificationService service) => _service = service;

    /// <summary>Quantidade conhecida de não lidas (até <see cref="Cap"/>).</summary>
    public int Count { get; private set; }

    /// <summary>true quando há mais não lidas do que <see cref="Cap"/>.</summary>
    public bool HasMore { get; private set; }

    public string BadgeText => HasMore ? $"{Cap}+" : Count.ToString();

    public event Action? Changed;

    public async Task RefreshAsync()
    {
        try
        {
            var result = await _service.ListAsync(lida: false, limit: Cap);
            Count = result.Items.Count;
            HasMore = result.HasMore;
            Changed?.Invoke();
        }
        catch { /* não bloqueia o layout se a sondagem falhar (ex.: sem sessão ainda) */ }
    }

    /// <summary>Uma notificação foi lida/removida: ajusta localmente e, se o número era um
    /// teto ("20+"), busca de novo pra saber o valor real.</summary>
    public async Task DecrementAsync()
    {
        if (HasMore)
        {
            await RefreshAsync();
            return;
        }
        Count = Math.Max(0, Count - 1);
        Changed?.Invoke();
    }

    public void Clear()
    {
        Count = 0;
        HasMore = false;
        Changed?.Invoke();
    }
}
