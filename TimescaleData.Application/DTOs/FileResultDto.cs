using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Application.DTOs
{
    public record FileResultDto(
        Guid Id,
        string FileName,
        double TimeDeltaSeconds,
        DateTime FirstOperationDate,
        double AvgExecutionTime,
        double AvgValue,
        double MedianValue,
        double MaxValue,
        double MinValue,
        DateTime ProcessedAt
    );
}
