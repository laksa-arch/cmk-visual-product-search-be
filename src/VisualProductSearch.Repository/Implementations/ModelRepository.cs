using Microsoft.EntityFrameworkCore;
using VisualProductSearch.Domain.Entities;
using VisualProductSearch.Infrastructure.Persistence;
using VisualProductSearch.Repository.Interfaces;

namespace VisualProductSearch.Repository.Implementations;

public class ModelRepository : IModelRepository
{
    private readonly AppDbContext _dbContext;

    public ModelRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Model>> GetByModelCodesAsync(IEnumerable<string> modelCodes, CancellationToken cancellationToken = default)
    {
        var codes = modelCodes.Distinct().ToList();

        if (codes.Count == 0)
        {
            return new List<Model>();
        }

        return await _dbContext.Models
            .AsNoTracking()
            .Where(m => codes.Contains(m.ModelCode))
            .ToListAsync(cancellationToken);
    }
}
