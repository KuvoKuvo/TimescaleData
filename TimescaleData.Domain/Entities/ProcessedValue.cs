namespace TimescaleData.Domain.Entities
{
    public class ProcessedValue
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid FileResultId { get; private set; }

        public DateTime Date { get; private set; }

        public double ExecutionTime { get; private set; }

        public double Value { get; private set; }

        private ProcessedValue() { }

        public ProcessedValue(DateTime date, double executionTime, double value, Guid fileResultId = default)
        {
            Date = date.Kind == DateTimeKind.Utc ? date : DateTime.SpecifyKind(date, DateTimeKind.Utc);
            ExecutionTime = executionTime;
            Value = value;
            FileResultId = fileResultId;
        }

        public void SetFileResultId(Guid fileResultId)
        {
            FileResultId = fileResultId;
        }
    }
}
