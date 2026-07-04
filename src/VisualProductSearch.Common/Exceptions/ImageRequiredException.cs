using System.Net;

namespace VisualProductSearch.Common.Exceptions;

/// <summary>
/// Dilempar ketika FE tidak mengirimkan gambar (requirement 4a).
/// </summary>
public class ImageRequiredException : AppException
{
    public ImageRequiredException()
        : base("Gambar wajib diunggah.", HttpStatusCode.BadRequest)
    {
    }
}
