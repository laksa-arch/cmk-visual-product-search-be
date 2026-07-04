namespace VisualProductSearch.Dto.Responses;

/// <summary>
/// Response akhir yang dikirim backend-api ke FE (requirement 7).
/// </summary>
public class ProductSearchResponse
{
    public bool Found { get; set; }

    public int TotalMatches { get; set; }

    public List<ProductItemDto> Products { get; set; } = new();
}

/// <summary>
/// Seluruh kolom tabel "model" + confidence score dari ml-service untuk model tersebut.
/// </summary>
public class ProductItemDto
{
    public Guid Id { get; set; }

    public string ModelCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CharCode { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public double Confidence { get; set; }
}
