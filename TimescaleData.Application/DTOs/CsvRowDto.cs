namespace TimescaleData.Application.DTOs
{
    public record CsvRowDto(
        int RowNumber,
        string? DateRaw,
        string? ExecutionTimeRaw,
        string? ValueRaw
    );
}
