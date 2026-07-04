using System.Text.Json.Serialization;

namespace VisualProductSearch.Dto.MlService;

/// <summary>
/// Bentuk response sukses dari ml-service: POST {baseUrl}/search/image
/// </summary>
public class MlSearchSuccessResponse
{
    [JsonPropertyName("found")]
    public bool Found { get; set; }

    [JsonPropertyName("matches")]
    public List<MlMatch> Matches { get; set; } = new();

    [JsonPropertyName("total_matches")]
    public int TotalMatches { get; set; }
}

public class MlMatch
{
    [JsonPropertyName("characteristics")]
    public List<MlCharacteristic> Characteristics { get; set; } = new();

    [JsonPropertyName("confidence")]
    public double Confidence { get; set; }

    /// <summary>
    /// PENTING: nilai ini dicocokkan ke kolom "model_code" di database (bukan primary key "id").
    /// </summary>
    [JsonPropertyName("model_id")]
    public string ModelId { get; set; } = string.Empty;
}

public class MlCharacteristic
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("score")]
    public double Score { get; set; }
}
