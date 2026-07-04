namespace VisualProductSearch.Common.Options;

/// <summary>
/// Konfigurasi koneksi ke ml-service, di-bind dari appsettings.json section "MlService".
/// </summary>
public class MlServiceOptions
{
    public const string SectionName = "MlService";

    /// <summary>
    /// Contoh: http://localhost:8000
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Contoh: /search/image
    /// </summary>
    public string ImageSearchEndpoint { get; set; } = "/search/image";

    public int TimeoutSeconds { get; set; } = 30;
}
