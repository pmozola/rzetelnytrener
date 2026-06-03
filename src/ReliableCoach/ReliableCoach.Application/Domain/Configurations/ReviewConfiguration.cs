using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReliableCoach.Application.Domain.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.ReviewId);

        builder.Property(r => r.ReviewId).ValueGeneratedOnAdd();

        builder.Property(r => r.Comment)
            .HasMaxLength(2000)
            .IsRequired();
        
        builder.Property(r => r.Rating)
            .IsRequired();
        
        builder.Property(r => r.CreatedAt)
            .IsRequired();
        
        builder.Property(r => r.Visible)
            .IsRequired();
        
        builder.Property(r => r.CoachingDurationInMonths)
            .IsRequired();
        
        builder.HasOne(r => r.Coach)
            .WithMany()
            .HasForeignKey(r => r.CoachId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(r => r.Reviewer)
            .WithMany()
            .HasForeignKey(r => r.ReviewerId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasOne(r => r.CoachedAtPlatform)
            .WithMany()
            .HasForeignKey(r => r.PlatformId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();
        
        builder.Property(r => r.Coached)
            .HasConversion(
                v => System.Text.Json.JsonSerializer.Serialize(v),
                v => System.Text.Json.JsonSerializer.Deserialize<List<CoachType>>(v) ?? new List<CoachType>()
            );
    }
}

