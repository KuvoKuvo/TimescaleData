using FluentValidation;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TimescaleData.Application.DTOs;

namespace TimescaleData.Application.Validators
{
    public class CsvRowValidator : AbstractValidator<CsvRowDto>
    {
        private static readonly DateTime MinAllowedDate = new(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public CsvRowValidator()
        {
            RuleFor(x => x.DateRaw)
            .NotEmpty().WithMessage(x => $"Строка {x.RowNumber}: Поле Date отсутствует.")
            .Must(BeValidUtcDate).WithMessage(x => $"Строка {x.RowNumber}: " +
            $"Поле Date имеет неверный формат ISO 8601 UTC или выходит за границы (2000-01-01 - текущее время).");

            RuleFor(x => x.ExecutionTimeRaw)
                .NotEmpty().WithMessage(x => $"Строка {x.RowNumber}: Поле ExecutionTime отсутствует.")
                .Must(BeValidExecutionTime).WithMessage(x => $"Строка {x.RowNumber}: ExecutionTime должно быть числом и >= 0.");

            RuleFor(x => x.ValueRaw)
                .NotEmpty().WithMessage(x => $"Строка {x.RowNumber}: Поле Value отсутствует.")
                .Must(BeValidValue).WithMessage(x => $"Строка {x.RowNumber}: Value должно быть числом и >= 0.");
        }

        private bool BeValidUtcDate(string? dateStr)
        {
            if (string.IsNullOrWhiteSpace(dateStr)) return false;

            if (!DateTime.TryParse(dateStr, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal 
                | DateTimeStyles.AssumeUniversal, out var parsedDate))
            {
                return false;
            }

            var utcNow = DateTime.UtcNow;
            return parsedDate >= MinAllowedDate && parsedDate <= utcNow;
        }

        private bool BeValidExecutionTime(string? execTimeStr)
        {
            if (string.IsNullOrWhiteSpace(execTimeStr)) return false;

            if (!double.TryParse(execTimeStr, CultureInfo.InvariantCulture, out var execTime))
            {
                return false;
            }

            return execTime >= 0;
        }

        private bool BeValidValue(string? valueStr)
        {
            if (string.IsNullOrWhiteSpace(valueStr)) return false;

            if (!double.TryParse(valueStr, CultureInfo.InvariantCulture, out var val))
            {
                return false;
            }

            return val >= 0;
        }
    }
}
