using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReliableCoach.Application.Domain.Configurations;

public class PlatformConfiguration : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.ToTable("Platforms");

        builder.HasKey(p => p.PlatformId);

        builder.Property(p => p.PlatformId).ValueGeneratedOnAdd();
        
        builder.Property(p => p.PlatformName)
            .HasMaxLength(255)
            .IsRequired();
    }
}

