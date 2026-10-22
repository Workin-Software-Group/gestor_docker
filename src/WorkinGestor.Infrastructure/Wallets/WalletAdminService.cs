using WorkinGestor.Application.Common;
using WorkinGestor.Application.Wallets;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Wallets;

internal sealed class WalletAdminService : IWalletAdminService
{
    private readonly WorkinApiClient _api;
    public WalletAdminService(WorkinApiClient api) => _api = api;

    public async Task<WalletDetail> GetByUserAsync(string usuarioId, int limit = 20, string? cursor = null, CancellationToken ct = default)
    {
        var path = $"admin/wallets/{Uri.EscapeDataString(usuarioId)}?limit={limit}";
        if (!string.IsNullOrEmpty(cursor)) path += $"&cursor={Uri.EscapeDataString(cursor)}";

        // "data" é um objeto (saldos + movimentos) e a paginação do extrato vem no "meta".
        var envelope = await _api.GetEnvelopeAsync<WalletDetail>(path, ct);
        var wallet = envelope.Data ?? throw new ApiException(System.Net.HttpStatusCode.OK, "EMPTY_RESPONSE", "Resposta vazia da API");
        wallet.HasMore = envelope.Meta?.HasMore ?? false;
        wallet.NextCursor = envelope.Meta?.NextCursor;
        return wallet;
    }
}
