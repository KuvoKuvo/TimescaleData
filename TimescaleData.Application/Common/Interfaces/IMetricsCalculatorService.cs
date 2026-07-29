using TimescaleData.Domain.Entities;

namespace TimescaleData.Application.Common.Interfaces
{
    public interface IMetricsCalculatorService
    {
        /// <summary>
        /// Рассчитывает агрегированный результат FileResult на основе спарсенного списка строк
        /// </summary>
        FileResult CalculateMetrics(string fileName, IReadOnlyList<ProcessedValue> values);
    }
}
