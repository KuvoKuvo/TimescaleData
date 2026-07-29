using System;
using System.Collections.Generic;
using System.Text;
using TimescaleData.Application.DTOs;
using TimescaleData.Domain.Models;

namespace TimescaleData.Application.Common.Interfaces
{
    public interface IFileProcessingService
    {
        /// <summary>
        /// Парсит CSV поток, рассчитывает метрики, удаляет старые данные при повторе и сохраняет результат в транзакции
        /// </summary>
        Task<FileResultDto> ProcessAndSaveCsvAsync(string fileName, Stream fileStream, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получает список результатов, отфильтрованных по критериям
        /// </summary>
        Task<IReadOnlyList<FileResultDto>> GetFilteredResultsAsync(ResultFilter filter, CancellationToken cancellationToken = default);

        /// <summary>
        /// Получает 10 последних записей Values для конкретного файла
        /// </summary>
        Task<IReadOnlyList<ProcessedValueDto>> GetLatestValuesByFileNameAsync(string fileName, CancellationToken cancellationToken = default);
    }
}
