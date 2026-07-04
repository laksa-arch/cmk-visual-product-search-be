using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using VisualProductSearch.Common.Exceptions;
using VisualProductSearch.Common.Wrappers;

namespace VisualProductSearch.Common.Middleware;

/// <summary>
/// Menangkap semua exception yang terjadi selama request pipeline dan mengubahnya
/// menjadi response JSON yang konsisten untuk FE (requirement 4a & 6b).
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Handled application exception: {Message}", ex.Message);
            await WriteErrorAsync(context, ex.StatusCode, ex.Message, ExtractDetails(ex));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "Terjadi kesalahan pada server.", null);
        }
    }

    private static IReadOnlyList<string>? ExtractDetails(AppException ex) => ex switch
    {
        MlServiceValidationException validationEx => validationEx.Details,
        _ => null
    };

    private static Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string message, IReadOnlyList<string>? details)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var body = new ApiErrorResponse
        {
            Message = message,
            Details = details
        };

        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(json);
    }
}
