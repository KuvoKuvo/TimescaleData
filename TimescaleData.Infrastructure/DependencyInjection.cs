using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TimescaleData.Domain.Repositories;
using TimescaleData.Infrastructure.Persistence;
using TimescaleData.Infrastructure.Repositories;

namespace TimescaleData.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IFileResultRepository, FileResultRepository>();
            services.AddScoped<IProcessedValueRepository, ProcessedValueRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
