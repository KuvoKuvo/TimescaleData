using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<FileResult> FileResults => Set<FileResult>();
        public DbSet<ProcessedValue> ProcessedValues => Set<ProcessedValue>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
