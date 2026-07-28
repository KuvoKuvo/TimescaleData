using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Application.DTOs
{
    public record ProcessedValueDto(
        Guid Id,
        DateTime Date,
        double ExecutionTime,
        double Value
    );
}
