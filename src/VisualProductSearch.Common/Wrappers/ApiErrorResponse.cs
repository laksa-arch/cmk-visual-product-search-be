namespace VisualProductSearch.Common.Wrappers;

/// <summary>
/// Bentuk response error yang konsisten dikirim ke FE untuk semua kasus gagal
/// (gambar tidak ada, error dari ml-service, atau error tak terduga lainnya).
/// </summary>
public class ApiErrorResponse
{
    public string Message { get; set; } = string.Empty;

    public IReadOnlyList<string>? Details { get; set; }
}
