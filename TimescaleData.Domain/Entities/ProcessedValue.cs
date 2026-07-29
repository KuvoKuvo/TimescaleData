using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Domain.Entities
{
    public class ProcessedValue
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid FileResultId { get; private set; }

        public DateTime Date { get; private set; }

        public double ExecutionTime { get; private set; }

        public double Value { get; private set; }

        private ProcessedValue() { }

        public ProcessedValue(DateTime date, double executionTime, double value)
        {
            Id = Guid.NewGuid();
            Date = date.Kind == DateTimeKind.Utc ? date : DateTime.SpecifyKind(date, DateTimeKindUtc);
            ExecutionTime = executionTime;
            Value = value;
        }

        private const DateTimeKind DateTimeKindUtc = DateTimeKind.Utc;
    }
}
