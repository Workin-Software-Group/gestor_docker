namespace WorkinGestor.Infrastructure.Api;

/// <summary>
/// Opções de configuração do WorkinApiClient, carregadas da seção "WorkinApi" do appsettings.json.
/// </summary>
public sealed class WorkinApiOptions
{
    public const string SectionName = "WorkinApi";

    /// <summary>URL base da API, ex.: "http://localhost:8000/api/v1"</summary>
    public string BaseUrl { get; set; } = "http://localhost:8000/api/v1";

    /// <summary>Timeout das requisições em segundos.</summary>
    public int TimeoutSeconds { get; set; } = 30;
}
