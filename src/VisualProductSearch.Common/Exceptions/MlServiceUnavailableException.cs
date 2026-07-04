using System.Net;

namespace VisualProductSearch.Common.Exceptions;

/// <summary>
/// Dilempar ketika ml-service tidak bisa dihubungi / mengembalikan error tak terduga
/// (timeout, 5xx, response tidak valid, dsb). (requirement 6b)
/// </summary>
public class MlServiceUnavailableException : AppException
{
    public MlServiceUnavailableException(string message)
        : base(message, HttpStatusCode.BadGateway)
    {
    }
}
