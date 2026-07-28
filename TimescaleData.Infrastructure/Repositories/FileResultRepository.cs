using Microsoft.EntityFrameworkCore;
using TimescaleData.Domain.Entities;
using TimescaleData.Domain.Models;
using TimescaleData.Domain.Repositories;
using TimescaleData.Infrastructure.Persistence;

namespace TimescaleData.Infrastructure.Repositories
{
    public class FileResultRepository : IFileResultRepository
    {
        private readonly AppDbContext _context;

        public FileResultRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<FileResult?> GetByFileNameAsync(string fileName, CancellationToken cancellationToken = default)
        {
            return _context.FileResults
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.FileName == fileName, cancellationToken);
        }

        public async Task DeleteByFileNameAsync(string fileName, CancellationToken cancellationToken = default)
        {
            var existing = await _context.FileResults
                .FirstOrDefaultAsync(x => x.FileName == fileName, cancellationToken);

            if (existing != null)
            {
                _context.FileResults.Remove(existing);
            }
        }

        public async Task AddAsync(FileResult fileResult, CancellationToken cancellationToken = default)
        {
            await _context.FileResults.AddAsync(fileResult, cancellationToken);
        }

        public async Task<IReadOnlyList<FileResult>> GetFilteredAsync(ResultFilter filter, CancellationToken cancellationToken = default)
        {
            var query = _context.FileResults.AsNoTracking().AsQueryable();


            if (!string.IsNullOrWhiteSpace(filter.FileName))
                query = query.Where(x => x.FileName.Contains(filter.FileName));

            if (filter.FirstOperationDateFrom.HasValue)
                query = query.Where(x => x.FirstOperationDate >= filter.FirstOperationDateFrom.Value);

            if (filter.FirstOperationDateTo.HasValue)
                query = query.Where(x => x.FirstOperationDate <= filter.FirstOperationDateTo.Value);

            if (filter.AvgValueFrom.HasValue)
                query = query.Where(x => x.AvgValue >= filter.AvgValueFrom.Value);

            if (filter.AvgValueTo.HasValue)
                query = query.Where(x => x.AvgValue <= filter.AvgValueTo.Value);

            if (filter.AvgExecutionTimeFrom.HasValue)
                query = query.Where(x => x.AvgExecutionTime >= filter.AvgExecutionTimeFrom.Value);

            if (filter.AvgExecutionTimeTo.HasValue)
                query = query.Where(x => x.AvgExecutionTime <= filter.AvgExecutionTimeTo.Value);

            return await query.OrderByDescending(x => x.ProcessedAt).ToListAsync(cancellationToken);
        }
    }
}
