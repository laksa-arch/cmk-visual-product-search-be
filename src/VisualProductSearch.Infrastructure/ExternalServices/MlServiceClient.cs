using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VisualProductSearch.Common.Exceptions;
using VisualProductSearch.Common.Options;
using VisualProductSearch.Dto.MlService;

namespace VisualProductSearch.Infrastructure.ExternalServices;

/// <summary>
/// Adapter HTTP untuk memanggil ml-service di endpoint {BaseUrl}{ImageSearchEndpoint}
/// (default: http://localhost:8000/search/image).
/// </summary>
public class MlServiceClient : IMlServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly MlServiceOptions _options;
    private readonly ILogger<MlServiceClient> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public MlServiceClient(HttpClient httpClient, IOptions<MlServiceOptions> options, ILogger<MlServiceClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<MlSearchSuccessResponse> SearchByImageAsync(
        Stream imageStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        using var content = new MultipartFormDataContent();
        using var streamContent = new StreamContent(imageStream);
        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
            string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType);

        // "file" adalah nama field default yang lazim dipakai FastAPI/ml-service untuk upload gambar.
        content.Add(streamContent, "image", fileName);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.PostAsync(_options.ImageSearchEndpoint, content, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            _logger.LogError(ex, "Gagal menghubungi ml-service");
            throw new MlServiceUnavailableException("Tidak dapat menghubungi ml-service. Silakan coba lagi.");
        }

        if (response.StatusCode == HttpStatusCode.UnprocessableEntity || response.StatusCode == HttpStatusCode.BadRequest)
        {
            var validationBody = await SafeReadAsync<MlValidationErrorResponse>(response, cancellationToken);
            var messages = validationBody?.Detail.Select(d => d.Msg).ToList() ?? new List<string> { "Permintaan ditolak oleh ml-service." };
            throw new MlServiceValidationException(messages);
        }

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("ml-service mengembalikan status {StatusCode}", response.StatusCode);
            throw new MlServiceUnavailableException($"ml-service mengembalikan status tidak terduga: {(int)response.StatusCode}.");
        }

        var result = await SafeReadAsync<MlSearchSuccessResponse>(response, cancellationToken);
        if (result is null)
        {
            throw new MlServiceUnavailableException("Response dari ml-service tidak valid.");
        }

        return result;
    }

    private async Task<T?> SafeReadAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Gagal mem-parsing response ml-service");
            return default;
        }
    }
}
