using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Posts>
{
    public void Configure(EntityTypeBuilder<Posts> builder)
    {
        builder.HasKey(post => post.Id);

        builder.Property(post => post.UserId)
            .IsRequired();

        builder.Property(post => post.Content)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(post => post.CreatedAt)
            .IsRequired();

        builder.ToTable("Posts");
    }
}