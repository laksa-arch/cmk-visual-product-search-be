using VisualProductSearch.Dto.MlService;

namespace VisualProductSearch.Infrastructure.ExternalServices;

public interface IMlServiceClient
{
    /// <summary>
    /// Mengirim gambar ke ml-service (POST /search/image) dan mengembalikan hasil pencarian.
    /// Melempar MlServiceValidationException jika ml-service mengembalikan validation error,
    /// dan MlServiceUnavailableException jika ml-service tidak bisa dihubungi / error tak terduga.
    /// </summary>
    Task<MlSearchSuccessResponse> SearchByImageAsync(
        Stream imageStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);
}
