using System.Net;

namespace VisualProductSearch.Common.Exceptions;

/// <summary>
/// Dilempar ketika ml-service mengembalikan response validation error (skema "detail").
/// (requirement 6b)
/// </summary>
public class MlServiceValidationException : AppException
{
    public IReadOnlyList<string> Details { get; }

    public MlServiceValidationException(IEnumerable<string> details)
        : base("ml-service menolak permintaan (validation error).", HttpStatusCode.BadRequest)
    {
        Details = details.ToList();
    }
}
