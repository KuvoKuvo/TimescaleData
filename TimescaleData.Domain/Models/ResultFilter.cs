using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Domain.Models
{
    public record ResultFilter(
    string? FileName = null,
    DateTime? FirstOperationDateFrom = null,
    DateTime? FirstOperationDateTo = null,
    double? AvgValueFrom = null,
    double? AvgValueTo = null,
    double? AvgExecutionTimeFrom = null,
    double? AvgExecutionTimeTo = null
    );
}
