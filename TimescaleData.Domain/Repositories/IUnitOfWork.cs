using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Domain.Repositories
{
    public interface IUnitOfWork
    {
        // Запускает транзакцию БД
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        // Фиксирует транзакцию БД
        Task CommitAsync(CancellationToken cancellationToken = default);

        // Откатывает изменения
        Task RollbackAsync(CancellationToken cancellationToken = default);

        // Сохраняет изменения в контексте
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
