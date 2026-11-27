namespace WorkinGestor.Infrastructure.Api;

/// <summary>
/// Estado da sessão com a API compartilhado por todo o circuito (scoped).
///
/// Existe porque o <see cref="WorkinApiClient"/> é um typed HttpClient — registrado como
/// <b>transient</b> pelo <c>AddHttpClient&lt;T&gt;</c>. Cada serviço recebe a sua própria instância,
/// então um evento declarado no cliente só chegaria a quem assinou aquela instância específica
/// (o layout nunca ficava sabendo de um 401 vindo de uma tela). Aqui o evento e a trava da
/// renovação de token são únicos por circuito.
/// </summary>
public sealed class ApiSession
{
    /// <summary>
    /// Disparado quando a API principal responde 401/403 e não foi possível renovar o token.
    /// O layout assina isso pra encerrar a sessão local e mandar de volta pro login.
    /// </summary>
    public event Action? Unauthorized;

    /// <summary>Uma renovação por vez: o refresh token é rotativo, duas renovações simultâneas derrubariam a sessão.</summary>
    internal SemaphoreSlim RefreshLock { get; } = new(1, 1);

    internal void RaiseUnauthorized() => Unauthorized?.Invoke();
}
