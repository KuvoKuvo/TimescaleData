using TimescaleData.Domain.Entities;

namespace TimescaleData.Application.Common.Interfaces
{
    public interface ICsvParserService
    {
        /// <summary>
        /// Парсит и валидирует поток CSV файла. 
        /// Выбрасывает ValidationException с полным описанием проблем, если файл невалиден.
        /// </summary>
        Task<List<ProcessedValue>> ParseAndValidateStreamAsync(Stream stream, CancellationToken cancellationToken = default);
    }
}
