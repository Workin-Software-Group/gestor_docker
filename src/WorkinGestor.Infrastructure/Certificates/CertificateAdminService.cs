using WorkinGestor.Application.Certificates;
using WorkinGestor.Application.Common;
using WorkinGestor.Infrastructure.Api;

namespace WorkinGestor.Infrastructure.Certificates;

internal sealed class CertificateAdminService : ICertificateAdminService
{
    private readonly WorkinApiClient _api;
    public CertificateAdminService(WorkinApiClient api) => _api = api;

    public Task<PagedResult<CertificateItem>> ListAsync(CertificateFilter filter, CancellationToken ct = default)
    {
        var query = new List<string> { $"limit={filter.Limit}" };
        if (!string.IsNullOrEmpty(filter.Status))
            query.Add($"status={Uri.EscapeDataString(filter.Status)}");
        if (!string.IsNullOrEmpty(filter.PrestadorId))
            query.Add($"prestador_id={Uri.EscapeDataString(filter.PrestadorId)}");
        if (!string.IsNullOrEmpty(filter.Cursor))
            query.Add($"cursor={Uri.EscapeDataString(filter.Cursor)}");

        return _api.GetPagedAsync<CertificateItem>("admin/certificados?" + string.Join("&", query), ct);
    }

    public async Task<CertificateItem> GetAsync(string certificateId, CancellationToken ct = default)
    {
        var item = await _api.GetAsync<CertificateItem>($"admin/certificados/{Uri.EscapeDataString(certificateId)}", ct);
        // O link vai para src/href na tela: só http(s) passa.
        item.ArquivoUrl = SafeUrl.HttpOnly(item.ArquivoUrl);
        return item;
    }

    public Task<CertificateItem> ApproveAsync(string certificateId, CancellationToken ct = default)
        => _api.PatchAsync<CertificateItem>(
            $"admin/certificados/{Uri.EscapeDataString(certificateId)}/approve", new { }, ct);

    public Task<CertificateItem> RejectAsync(string certificateId, string motivo, CancellationToken ct = default)
        => _api.PatchAsync<CertificateItem>(
            $"admin/certificados/{Uri.EscapeDataString(certificateId)}/reject", new { motivo }, ct);
}
