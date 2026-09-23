using WorkinGestor.Application.Common;
using WorkinGestor.Application.Kyc;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Kyc;

internal sealed class KycService : IKycService
{
    private readonly WorkinApiClient _api;
    public KycService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<KycListItem>> ListPendingAsync(KycListFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<KycListItem>("admin/kyc/pending?" + string.Join("&", query), ct);
    }

    public Task ApproveAsync(string kycId, CancellationToken ct = default)
        => _api.PatchAsync<object>($"kyc/{Uri.EscapeDataString(kycId)}/approve", null, ct);

    public Task RejectAsync(string kycId, string motivo, CancellationToken ct = default)
        => _api.PatchAsync<object>(
            $"kyc/{Uri.EscapeDataString(kycId)}/reject",
            new { motivo },
            ct);

    public async Task<string> GetFileDataUrlAsync(string caminho, CancellationToken ct = default)
    {
        // caminho vem do backend como "kyc/<usuario_id>/<arquivo>"
        var relativo = caminho.TrimStart('/');
        if (relativo.StartsWith("kyc/", StringComparison.OrdinalIgnoreCase))
            relativo = relativo["kyc/".Length..];
        var (bytes, contentType) = await _api.GetBytesAsync("kyc/files/" + relativo, ct);
        return $"data:{contentType};base64,{Convert.ToBase64String(bytes)}";
    }
}
