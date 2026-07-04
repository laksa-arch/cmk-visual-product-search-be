using System.Net;

namespace VisualProductSearch.Common.Exceptions;

/// <summary>
/// Base exception untuk semua business/handled exception di aplikasi ini.
/// Ditangkap oleh ExceptionHandlingMiddleware dan dipetakan ke response HTTP yang sesuai.
/// </summary>
public abstract class AppException : Exception
{
    public HttpStatusCode StatusCode { get; }

    protected AppException(string message, HttpStatusCode statusCode) : base(message)
    {
        StatusCode = statusCode;
    }
}
