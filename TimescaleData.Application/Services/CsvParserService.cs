using FluentValidation.Results;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Cryptography;
using TimescaleData.Application.Common.Interfaces;
using TimescaleData.Application.DTOs;
using TimescaleData.Application.Validators;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Application.Services
{
    public class CsvParserService : ICsvParserService
    {
        private readonly CsvRowValidator _validator = new();

        public async Task<List<ProcessedValue>> ParseAndValidateStreamAsync(Stream stream, CancellationToken cancellationToken = default)
        {
            using var reader = new StreamReader(stream);

            var parsedValues = new List<ProcessedValue>();
            var validationErrors = new List<string>();
            int rowNumber = 0;

            string? line = await reader.ReadLineAsync(cancellationToken);
            if(line == null)
            {
                throw new ValidationException("Файл пуст");
            }

            if (line.StartsWith("Date", StringComparison.OrdinalIgnoreCase))
            {
                line = await reader.ReadLineAsync(cancellationToken);
            }

            while (line != null)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!string.IsNullOrWhiteSpace(line))
                {
                    rowNumber++;

                    if (rowNumber > 10000)
                    {
                        throw new ValidationException("Количество строк в файле превышает максимально допустимый лимит в 10 000");
                    }

                    var rowDto = ParseLineToDto(line.AsSpan(), rowNumber);

                    var validationResult = _validator.Validate(rowDto);

                    if (!validationResult.IsValid)
                    {
                        validationErrors.AddRange(validationResult.Errors.Select(e => e.ErrorMessage));
                    }
                    else if (validationErrors.Count == 0)
                    {
                        var date = DateTime.Parse(rowDto.DateRaw!, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);
                        var execTime = double.Parse(rowDto.ExecutionTimeRaw!, CultureInfo.InvariantCulture);
                        var val = double.Parse(rowDto.ValueRaw!, CultureInfo.InvariantCulture);

                        parsedValues.Add(new ProcessedValue(date, execTime, val));
                    }
                }

                line = await reader.ReadLineAsync(cancellationToken);
            }

            if (rowNumber < 1)
            {
                throw new ValidationException("Файл должен содержать минимум 1 строку данных");
            }

            if (validationErrors.Count > 0)
            {
                throw new ValidationException(string.Join("\n", validationErrors));
            }

            return parsedValues;
        }

        // Парсит строку CSV вида "Date;ExecutionTime;Value" без лишних выделений в куче
        private static CsvRowDto ParseLineToDto(ReadOnlySpan<char> span, int rowNumber)
        {
            string? dateRaw = null;
            string? execTimeRaw = null;
            string? valueRaw = null;

            int delimiterIndex1 = span.IndexOf(';');
            if(delimiterIndex1 != -1)
            {
                dateRaw = span[..delimiterIndex1].Trim().ToString();
                var remaining = span[(delimiterIndex1 + 1)..];

                int delimiterIndex2 = remaining.IndexOf(';');
                if (delimiterIndex2 != -1)
                {
                    execTimeRaw = remaining[..delimiterIndex2].Trim().ToString();
                    valueRaw = remaining[(delimiterIndex2 + 1)..].Trim().ToString();
                }
                else
                {
                    execTimeRaw = remaining.Trim().ToString();
                }
            }
            else
            {
                dateRaw = span.Trim().ToString();
            }

            return new CsvRowDto(rowNumber, dateRaw, execTimeRaw, valueRaw);
        }
    }
}
