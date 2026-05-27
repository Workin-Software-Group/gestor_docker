using System.Text.Json.Serialization;

namespace WorkinGestor.Application.Categories;

public sealed class CategoryItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("is_ativo")] public bool IsAtivo { get; set; }
}
