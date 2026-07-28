using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Domain.Entities
{
    public class FileResult
    {
        public Guid Id { get; private set; }

        public string FileName { get; private set; } = string.Empty;

        public double TimeDeltaSeconds { get; private set; }

        public DateTime FirstOperationDate { get; private set; }

        public double AvgExecutionTime { get; private set; }

        public double AvgValue { get; private set; }

        public double MedianValue { get; private set; }

        public double MaxValue { get; private set; }

        public double MinValue { get; private set; }

        public DateTime ProcessedAt { get; private set; }

        public IReadOnlyCollection<ProcessedValue> Values => _values.AsReadOnly();
        private readonly List<ProcessedValue> _values = [];

        private FileResult() { }

        public FileResult(
            string fileName,
            double timeDeltaSeconds,
            DateTime firstOperationDate,
            double avgExecutionTime,
            double avgValue,
            double medianValue,
            double maxValue,
            double minValue,
            IEnumerable<ProcessedValue> values)
        {
            Id = Guid.NewGuid();
            FileName = fileName;
            TimeDeltaSeconds = timeDeltaSeconds;
            FirstOperationDate = firstOperationDate.Kind == DateTimeKind.Utc
                ? firstOperationDate
                : DateTime.SpecifyKind(firstOperationDate, DateTimeKind.Utc);
            AvgExecutionTime = avgExecutionTime;
            AvgValue = avgValue;
            MedianValue = medianValue;
            MaxValue = maxValue;
            MinValue = minValue;
            ProcessedAt = DateTime.UtcNow;

            _values = values.ToList();
        }
    }
}
