using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Text;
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
            var connection = (NpgsqlConnection)_context.Database.GetDbConnection();
            if(connection.State != System.Data.ConnectionState.Open)
            {
                await connection.OpenAsync(cancellationToken);
            }

            var currTransaction = _context.Database.CurrentTransaction?.GetDbTransaction() as NpgsqlTransaction;

            using var writer = await connection.BeginBinaryImportAsync(
                "COPY \"Values\" (\"Id\", \"FileResultId\", \"Date\", \"ExecutionTime\", \"Value\") FROM STDIN (FORMAT BINARY)",
                cancellationToken);

            foreach (var item in values)
            {
                await writer.StartRowAsync(cancellationToken);
                await writer.WriteAsync(item.Id, NpgsqlDbType.Uuid, cancellationToken);
                await writer.WriteAsync(item.FileResultId, NpgsqlDbType.Uuid, cancellationToken);
                await writer.WriteAsync(item.Date, NpgsqlDbType.TimestampTz, cancellationToken);
                await writer.WriteAsync(item.ExecutionTime, NpgsqlDbType.Double, cancellationToken);
                await writer.WriteAsync(item.Value, NpgsqlDbType.Double, cancellationToken);
            }

            await writer.CompleteAsync(cancellationToken);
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
