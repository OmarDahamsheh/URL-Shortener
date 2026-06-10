using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Persistence.Configurations;

public class ClickEventConfiguration : IEntityTypeConfiguration<ClickEvent>
{
    public void Configure(EntityTypeBuilder<ClickEvent> builder)
    {
        builder.HasKey(x=>x.Id);

        // these two indexes are critical for analytics query performance
        builder.HasIndex(x => x.ShortenedUrlId);
        builder.HasIndex(x => x.ClickedAt); 

        builder.HasOne(x => x.ShortenedUrl)
            .WithMany()
            .HasForeignKey(x => x.ShortenedUrlId);
    }
}