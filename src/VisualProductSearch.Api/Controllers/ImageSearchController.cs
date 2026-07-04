using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VisualProductSearch.Application.Interfaces;
using VisualProductSearch.Common.Exceptions;
using VisualProductSearch.Dto.Responses;

namespace VisualProductSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImageSearchController : ControllerBase
{
    private readonly IProductSearchService _productSearchService;

    public ImageSearchController(IProductSearchService productSearchService)
    {
        _productSearchService = productSearchService;
    }

    /// <summary>
    /// Menerima gambar dari FE (multipart/form-data, field "image"), meneruskannya ke ml-service,
    /// lalu mengembalikan daftar produk yang cocok dari database.
    /// </summary>
    /// <remarks>
    /// POST /api/imagesearch
    /// Body: form-data, field "image" berisi file gambar.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(ProductSearchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [RequestSizeLimit(10_000_000)] // 10 MB
    public async Task<ActionResult<ProductSearchResponse>> SearchByImage(
        [FromForm] IFormFile? image,
        CancellationToken cancellationToken)
    {
        // requirement 4a: gambar wajib ada
        if (image is null || image.Length == 0)
        {
            throw new ImageRequiredException();
        }

        await using var stream = image.OpenReadStream();

        var result = await _productSearchService.SearchByImageAsync(
            stream,
            image.FileName,
            image.ContentType,
            cancellationToken);

        return Ok(result);
    }
}
