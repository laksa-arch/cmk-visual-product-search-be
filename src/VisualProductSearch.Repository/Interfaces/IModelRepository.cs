using VisualProductSearch.Domain.Entities;

namespace VisualProductSearch.Repository.Interfaces;

public interface IModelRepository
{
    /// <summary>
    /// Mengambil seluruh baris "model" yang model_code-nya ada di dalam list yang diberikan.
    /// PENCARIAN BERDASARKAN model_code, BUKAN primary key id.
    /// </summary>
    Task<List<Model>> GetByModelCodesAsync(IEnumerable<string> modelCodes, CancellationToken cancellationToken = default);
}
