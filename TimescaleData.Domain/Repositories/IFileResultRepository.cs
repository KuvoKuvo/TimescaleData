using TimescaleData.Domain.Entities;
using TimescaleData.Domain.Models;

namespace TimescaleData.Domain.Repositories
{
    public interface IFileResultRepository
    {
        // Получает метаданные файла по имениx
        Task<FileResult?> GetByFileNameAsync (string fileName, CancellationToken cancellationToken = default);

        // Удаляет существующий результат и связанные с ним данные по имени файла (для перезаписи)
        Task DeleteByFileNameAsync(string fileName, CancellationToken cancellationToken = default);

        // Сохраняет агрегированный результат обработки файла
        Task AddAsync(FileResult fileResult, CancellationToken cancellationToken = default);

        // Получает список результатов по фильтрам
        Task<IReadOnlyList<FileResult>> GetFilteredAsync(ResultFilter filter, CancellationToken cancellationToken = default);
    }
}
