using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace TimescaleData.Infrastructure.Persistence
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // Временная строка подключения только для генерации миграций через CLI
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=timescale_db;Username=postgres;Password=postgrespassword");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
