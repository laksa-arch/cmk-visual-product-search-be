namespace VisualProductSearch.Domain.Entities;

/// <summary>
/// Entitas domain untuk tabel "model".
/// 1 model (model_code) = 1 characteristic (char_code) di database ini.
/// </summary>
public class Model
{
    public Guid Id { get; set; }

    public string ModelCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CharCode { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;
}
