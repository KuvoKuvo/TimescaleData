using FluentAssertions;
using TimescaleData.Application.Services;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Tests.Services
{
    public class MetricsCalculatorServiceTests
    {
        private readonly MetricsCalculatorService _sut = new();

        [Fact]
        public void CalculateMetrics_WithOddNumberOfValues_CalculatesCorrectMedianAndDelta()
        {
            var baseTime = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
            var values = new List<ProcessedValue>
            {
                new(baseTime, 1.5, 10.0),
                new(baseTime.AddSeconds(30), 2.0, 30.0),
                new(baseTime.AddSeconds(60), 1.0, 20.0)
            };

            var result = _sut.CalculateMetrics("test.csv", values);

            result.FileName.Should().Be("test.csv");
            result.MedianValue.Should().Be(20.0);
            result.MinValue.Should().Be(10.0);
            result.MaxValue.Should().Be(30.0);
            result.AvgValue.Should().Be(20.0);
            result.TimeDeltaSeconds.Should().Be(60.0);
            result.FirstOperationDate.Should().Be(baseTime);
        }

        [Fact]
        public void CalculateMetrics_WithEvenNumberOfValues_CalculatesAverageOfTwoMiddleValuesForMedian()
        {
            var baseTime = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
            var values = new List<ProcessedValue>
            {
                new(baseTime, 1.0, 10.0),
                new(baseTime.AddSeconds(10), 1.0, 20.0),
                new(baseTime.AddSeconds(20), 1.0, 30.0),
                new(baseTime.AddSeconds(30), 1.0, 40.0)
            };

            var result = _sut.CalculateMetrics("even_test.csv", values);

            result.MedianValue.Should().Be(25.0);
            result.AvgValue.Should().Be(25.0);
            result.AvgExecutionTime.Should().Be(1.0);
        }
    }
}
