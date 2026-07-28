using TimescaleData.Application.Common.Interfaces;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Application.Services
{
    public class MetricsCalculatorService : IMetricsCalculatorService
    {
        public FileResult CalculateMetrics(string fileName, IReadOnlyList<ProcessedValue> values)
        {
            if (values == null || values.Count == 0)
            {
                throw new ArgumentException("Коллекция значений не может быть пустой для расчета метрик", nameof(values));
            }

            int count = values.Count;

            DateTime minDate = values[0].Date;
            DateTime maxDate = values[0].Date;

            double sumExecutionTime = 0.0;
            double sumValue = 0.0;

            double minValue = values[0].Value;
            double maxValue = values[0].Value;

            double[] valueArray = new double[count];

            for(int i = 0; i < count; i++)
            {
                var item = values[i];

                valueArray[i] = item.Value;

                if (item.Date < minDate) minDate = item.Date;
                if (item.Date > maxDate) maxDate = item.Date;

                if (item.Value < minValue) minValue = item.Value;
                if (item.Value > maxValue) maxValue = item.Value;

                sumExecutionTime += item.ExecutionTime;
                sumValue += item.Value;
            }

            double timeDeltaSeconds = (maxDate - minDate).TotalSeconds;
            double avgExecutionTime = sumExecutionTime / count;
            double avgValue = sumValue / count;

            double medianValue = CalculateMedian(valueArray);

            return new FileResult(
                fileName: fileName,
                timeDeltaSeconds: timeDeltaSeconds,
                firstOperationDate: minDate,
                avgExecutionTime: avgExecutionTime,
                avgValue: avgValue,
                medianValue: medianValue,
                maxValue: maxValue,
                minValue: minValue,
                values: values
            );
        }

        private static double CalculateMedian(double[] numbers)
        {
            Array.Sort(numbers);

            int size = numbers.Length;
            int mid = size / 2;

            if (size % 2 != 0)
            {
                return numbers[mid];
            }

            return (numbers[mid - 1] + numbers[mid]) / 2.0;
        }
    }
}
