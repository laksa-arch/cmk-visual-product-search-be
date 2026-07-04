using VisualProductSearch.Domain.Entities;
using VisualProductSearch.Dto.Responses;

namespace VisualProductSearch.Dto.Mapping;

/// <summary>
/// Mapping manual entity Domain.Model -> Dto.ProductItemDto.
/// Dipisah sebagai layer sendiri (DTO/Mapping) sesuai kesepakatan 7-layer.
/// </summary>
public static class ProductMapper
{
    public static ProductItemDto ToProductItemDto(this Model model, double confidence)
    {
        return new ProductItemDto
        {
            Id = model.Id,
            ModelCode = model.ModelCode,
            Name = model.Name,
            CharCode = model.CharCode,
            ImageUrl = model.ImageUrl,
            Confidence = confidence
        };
    }
}
