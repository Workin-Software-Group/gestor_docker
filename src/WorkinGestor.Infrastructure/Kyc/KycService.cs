using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WorkinGestor.Application.Auth;
using WorkinGestor.Application.Common;
using WorkinGestor.Application.Kyc;
using WorkinGestor.Infrastructure.Api;
using WorkinGestor.Infrastructure.Auth;

namespace WorkinGestor.Infrastructure.Kyc;

internal sealed class KycService : IKycService
{
    private readonly WorkinApiClient _api;
    private readonly ITokenStorage _tokenStorage;
    private readonly ILogger<KycService> _logger;
    private readonly string _prefix;

    public KycService(WorkinApiClient api, ITokenStorage tokenStorage, IOptions<WorkinApiOptions> options, ILogger<KycService> logger)
    {
        _logger = logger;
        _api = api;
        _tokenStorage = tokenStorage;
        // O KYC pode apontar pra outra API (KycBaseUrl). URL absoluta no path faz o HttpClient
        // ignorar o BaseAddress; sem KycBaseUrl o path fica relativo e usa a API padrão.
        var kycBase = options.Value.KycBaseUrl;
        _prefix = string.IsNullOrWhiteSpace(kycBase) ? string.Empty : kycBase.TrimEnd('/') + "/";
    }

    private bool ApiSeparada => _prefix.Length > 0;

    public async Task SignInAsync(string email, string senha, CancellationToken ct = default)
    {
        if (!ApiSeparada) return;
        var response = await _api.PostAsync<LoginResponse>(_prefix + "auth/login", new { email, senha }, ct);
        await _tokenStorage.SetKycAccessTokenAsync(response.AccessToken);
    }

    public async Task<PagedResult<KycListItem>> ListPendingAsync(KycListFilter filter, CancellationToken ct = default)
    {
        await EnsureSessaoAsync();
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        // GET /admin/kyc/pending gera um link assinado por arquivo e derruba a fila inteira (502) se
        // um único arquivo falhar no Storage. O histórico filtrado por status traz os mesmos itens sem
        // URLs; os links são gerados só ao abrir o detalhe (GET /kyc/{id}).
        query.Add("status=PENDENTE");
        return await _api.GetPagedAsync<KycListItem>(_prefix + "admin/kyc?" + string.Join("&", query), ct);
    }

    public async Task<KycDetail> GetByIdAsync(string kycId, CancellationToken ct = default)
    {
        await EnsureSessaoAsync();
        var kyc = await _api.GetAsync<KycDetail>($"{_prefix}kyc/{Uri.EscapeDataString(kycId)}", ct);
        _logger.LogDebug("KYC {Id}: documento_url={Doc} selfie_url={Selfie}", kycId, kyc.DocumentoUrl, kyc.SelfieUrl);
        kyc.DocumentoUrl = UrlAbsoluta(kyc.DocumentoUrl);
        kyc.SelfieUrl = UrlAbsoluta(kyc.SelfieUrl);
        return kyc;
    }

    public Task ApproveAsync(string kycId, CancellationToken ct = default)
        => IgnoreStorageFailureAsync(
            _api.PatchAsync<object>($"{_prefix}kyc/{Uri.EscapeDataString(kycId)}/approve", null, ct));

    public Task RejectAsync(string kycId, string motivo, CancellationToken ct = default)
        => IgnoreStorageFailureAsync(
            _api.PatchAsync<object>(
                $"{_prefix}kyc/{Uri.EscapeDataString(kycId)}/reject",
                new { motivo },
                ct));

    // approve/reject gravam a decisão (db.commit) e só depois montam a resposta gerando os links
    // assinados dos arquivos. Se o Storage falha nessa etapa a API devolve 502 STORAGE_*, mas a
    // decisão já foi salva — então para o Gestor isso é sucesso.
    private async Task IgnoreStorageFailureAsync(Task<object> call)
    {
        try { await call; }
        catch (ApiException ex) when (ex.Code.StartsWith("STORAGE_", StringComparison.Ordinal))
        {
            _logger.LogWarning("KYC: decisão gravada, mas a API falhou ao gerar os links de resposta ({Code}).", ex.Code);
        }
    }

    // Signed URL relativa ("/api/v1/...") seria resolvida pelo navegador contra o próprio Gestor;
    // completa com o host da API que a emitiu.
    private string? UrlAbsoluta(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        if (Uri.IsWellFormedUriString(url, UriKind.Absolute)) return SafeUrl.HttpOnly(CorrigirSupabase(url));
        var baseUri = new Uri(ApiSeparada ? _prefix : _api.BaseAddress?.ToString() ?? "/", UriKind.Absolute);
        return SafeUrl.HttpOnly(new Uri(baseUri, url).ToString());
    }

    // A API monta a signed URL do Supabase sem o "/storage/v1" ("https://x.supabase.co/object/sign/..."),
    // que responde erro; o endereço certo é "https://x.supabase.co/storage/v1/object/sign/...".
    private static string CorrigirSupabase(string url)
    {
        var uri = new Uri(url);
        if (!uri.Host.EndsWith(".supabase.co", StringComparison.OrdinalIgnoreCase)
            || !uri.AbsolutePath.StartsWith("/object/", StringComparison.OrdinalIgnoreCase))
            return url;
        return new UriBuilder(uri) { Path = "/storage/v1" + uri.AbsolutePath }.Uri.ToString();
    }

    // Sessões abertas antes do login na API do KYC não têm o token dela — explica em vez de
    // deixar a API responder um "Not authenticated" genérico.
    private async Task EnsureSessaoAsync()
    {
        if (ApiSeparada && string.IsNullOrEmpty(await _tokenStorage.GetKycAccessTokenAsync()))
            throw new InvalidOperationException(
                "Sem acesso à API do KYC. Saia e entre novamente no Gestor. Se continuar, o login com este e-mail e senha foi recusado pela API do KYC (veja o log: \"Falha ao autenticar na API do KYC\").");
    }
}
