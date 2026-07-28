using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Application.DTOs
{
    public record CsvRowDto(
        int RowNumber,
        string? DateRaw,
        string? ExecutionTimeRaw,
        string? ValueRaw
    );
}
