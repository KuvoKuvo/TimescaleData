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

        public async Task AddRangeAsync(IEnumerable<ProcessedValue> values, CancellationToken cancellationToken = default)
        {
            await _context.ProcessedValues.AddRangeAsync(values, cancellationToken);
        }

        public async Task<IReadOnlyList<ProcessedValue>> GetLatestByFileNameAsync(string fileName, int count = 10, CancellationToken cancellationToken = default)
        {
            var fileResultId = await _context.FileResults
                .AsNoTracking()
                .Where(f => f.FileName == fileName)
                .Select(f => (Guid?)f.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (fileResultId == null)
            {
                return Array.Empty<ProcessedValue>();
            }

            return await _context.ProcessedValues
                .AsNoTracking()
                .Where(v => v.FileResultId == fileResultId.Value)
                .OrderByDescending(v => v.Date)
                .Take(count)
                .ToListAsync(cancellationToken);
        }
    }
}
