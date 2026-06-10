using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Persistence.Configurations;

public class UserConfiguration: IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(x => x.Id);
        
        // unique index — no two users can share the same email
        builder.Property(x => x.Email).IsRequired().HasMaxLength(255);
        
        builder.HasIndex(x => x.Email).IsUnique(); 
        
        builder.Property(x => x.PasswordHash).IsRequired();
        
        
    }
}