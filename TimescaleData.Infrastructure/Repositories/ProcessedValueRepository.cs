using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;
using TimescaleData.Domain.Entities;
using TimescaleData.Domain.Repositories;
using TimescaleData.Infrastructure.Persistence;

namespace TimescaleData.Infrastructure.Repositories
{
    public class ProcessedValueRepository : IProcessedValueRepository
    {
        private readonly AppDbContext _context;

        public ProcessedValueRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task BulkInsertAsync(IEnumerable<ProcessedValue> values, CancellationToken cancellationToken = default)
        {
            await _context.ProcessedValues.AddRangeAsync(values, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ProcessedValue>> GetLatestByFileNameAsync(string fileName, int count = 10, CancellationToken cancellationToken = default)
        {
            return await _context.ProcessedValues
                .AsNoTracking()
                .Where(v => _context.FileResults.Any(f => f.Id == v.FileResultId && f.FileName == fileName))
                .OrderByDescending(v => v.Date)
                .Take(count)
                .ToListAsync(cancellationToken);
        }
    }
}
