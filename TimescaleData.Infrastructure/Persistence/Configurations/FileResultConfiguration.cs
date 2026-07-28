using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TimescaleData.Domain.Entities;

namespace TimescaleData.Infrastructure.Persistence.Configurations
{
    public class FileResultConfiguration : IEntityTypeConfiguration<FileResult>
    {
        public void Configure(EntityTypeBuilder<FileResult> builder)
        {
            builder.ToTable("Result");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.FileName)
                .IsRequired()
                .HasMaxLength(255);

            builder.HasIndex(x => x.FileName)
                .IsUnique();

            builder.Property(x => x.FirstOperationDate)
                .HasColumnType("timestamp with time zone");
            
            builder.Property(x => x.ProcessedAt)
                .HasColumnType("timestamp with time zone");

            builder.HasMany(x => x.Values)
                .WithOne()
                .HasForeignKey(x => x.FileResultId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
