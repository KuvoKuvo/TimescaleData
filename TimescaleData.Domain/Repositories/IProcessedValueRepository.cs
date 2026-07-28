using System;
using System.Collections.Generic;
using System.Text;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Domain.Repositories
{
    public interface IProcessedValueRepository
    {
        // Пакетное сохранение точечных записей значений в БД
        Task BulkInsertAsync(IEnumerable<ProcessedValue> values, CancellationToken cancellationToken = default);

        // Получает последние N записей по имени файла, отсортированные по Date desc
        Task<IReadOnlyList<ProcessedValue>> GetLatestByFileNameAsync(string fileName, int count = 10, CancellationToken cancellationToken = default);
    }
}
