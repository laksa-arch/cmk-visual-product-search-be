using VisualProductSearch.Dto.Responses;

namespace VisualProductSearch.Application.Interfaces;

public interface IProductSearchService
{
    /// <summary>
    /// Orkestrasi utama: validasi gambar -> panggil ml-service -> cari produk di db
    /// berdasarkan model_code -> susun response untuk FE.
    /// </summary>
    Task<ProductSearchResponse> SearchByImageAsync(
        Stream imageStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);
}
