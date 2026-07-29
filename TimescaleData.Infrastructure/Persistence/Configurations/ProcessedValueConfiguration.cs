using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Persistence.Configurations
{
    public class ProcessedValueConfiguration : IEntityTypeConfiguration<ProcessedValue>
    {
        public void Configure(EntityTypeBuilder<ProcessedValue> builder)
        {
            builder.ToTable("Values");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Date)
                .HasColumnType("timestamp with time zone");

            builder.HasIndex(x => new { x.FileResultId, x.Date })
                .IsDescending(false, true);
        }
    }
}
