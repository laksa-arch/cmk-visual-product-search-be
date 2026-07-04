using Microsoft.Extensions.Logging;
using VisualProductSearch.Application.Interfaces;
using VisualProductSearch.Common.Exceptions;
using VisualProductSearch.Dto.Mapping;
using VisualProductSearch.Dto.Responses;
using VisualProductSearch.Infrastructure.ExternalServices;
using VisualProductSearch.Repository.Interfaces;

namespace VisualProductSearch.Application.Services;

public class ProductSearchService : IProductSearchService
{
    private readonly IMlServiceClient _mlServiceClient;
    private readonly IModelRepository _modelRepository;
    private readonly ILogger<ProductSearchService> _logger;

    public ProductSearchService(
        IMlServiceClient mlServiceClient,
        IModelRepository modelRepository,
        ILogger<ProductSearchService> logger)
    {
        _mlServiceClient = mlServiceClient;
        _modelRepository = modelRepository;
        _logger = logger;
    }

    public async Task<ProductSearchResponse> SearchByImageAsync(
        Stream imageStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        // requirement 4a: gambar wajib ada
        if (imageStream is null || imageStream.Length == 0)
        {
            throw new ImageRequiredException();
        }

        // step 4-5: kirim gambar ke ml-service, terima response
        var mlResult = await _mlServiceClient.SearchByImageAsync(imageStream, fileName, contentType, cancellationToken);

        // requirement 6a: found = false -> barang tidak ditemukan
        if (!mlResult.Found || mlResult.Matches.Count == 0)
        {
            return new ProductSearchResponse
            {
                Found = false,
                TotalMatches = 0,
                Products = new List<ProductItemDto>()
            };
        }

        // model_id dari ml-service sebenarnya adalah model_code di db (1 model = 1 char di db).
        var modelCodes = mlResult.Matches.Select(m => m.ModelId).Distinct().ToList();
        var confidenceByModelCode = mlResult.Matches
            .GroupBy(m => m.ModelId)
            .ToDictionary(g => g.Key, g => g.Max(m => m.Confidence));

        // step 6: cari data produk di db berdasarkan model_code
        var models = await _modelRepository.GetByModelCodesAsync(modelCodes, cancellationToken);

        var products = models
            .Select(m => m.ToProductItemDto(confidenceByModelCode.GetValueOrDefault(m.ModelCode)))
            .OrderByDescending(p => p.Confidence)
            .ToList();

        if (products.Count == 0)
        {
            _logger.LogInformation("ml-service menemukan {Count} match, tapi tidak ada yang cocok di database", mlResult.Matches.Count);
        }

        // step 7: susun response untuk FE
        return new ProductSearchResponse
        {
            Found = products.Count > 0,
            TotalMatches = products.Count,
            Products = products
        };
    }
}
