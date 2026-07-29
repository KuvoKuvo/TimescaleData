using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TimescaleData.Application.Common.Interfaces;
using TimescaleData.Application.Services;

namespace TimescaleData.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICsvParserService, CsvParserService>();
            services.AddScoped<IMetricsCalculatorService, MetricsCalculatorService>();
            services.AddScoped<IFileProcessingService, FileProcessingService>();

            return services;
        }
    }
}
