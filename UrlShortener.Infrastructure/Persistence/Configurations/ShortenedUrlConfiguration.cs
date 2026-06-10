using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Persistence.Configurations;

public class ShortenedUrlConfiguration : IEntityTypeConfiguration <ShortenedUrl>
{ 
    public void Configure(EntityTypeBuilder<ShortenedUrl> builder)
    {
        builder.HasKey(x=> x.Id);
        
        builder.Property(x=>x.OriginalUrl).IsRequired();
        
        builder.Property(x=>x.ShortCode).IsRequired().HasMaxLength(10);

        // unique index — no two rows can share a short code
        builder.HasIndex(x => x.ShortCode).IsUnique();
        
        builder.Property(x=>x.CustomAlias).HasMaxLength(50);
        
        // relationship: one User has many ShortenedUrls
        builder.HasOne<User>()
            .WithMany(u => u.ShortenedUrls)
            .HasForeignKey(x => x.UserId);
    }
}