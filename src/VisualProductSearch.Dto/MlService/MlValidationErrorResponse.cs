using System.Text.Json.Serialization;

namespace VisualProductSearch.Dto.MlService;

/// <summary>
/// Bentuk response validation error dari ml-service (biasanya HTTP 422).
/// </summary>
public class MlValidationErrorResponse
{
    [JsonPropertyName("detail")]
    public List<MlValidationDetail> Detail { get; set; } = new();
}

public class MlValidationDetail
{
    [JsonPropertyName("loc")]
    public List<object> Loc { get; set; } = new();

    [JsonPropertyName("msg")]
    public string Msg { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}
