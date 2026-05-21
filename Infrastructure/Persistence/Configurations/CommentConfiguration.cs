using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CommentConfiguration : IEntityTypeConfiguration<Comments>
{
    public void Configure(EntityTypeBuilder<Comments> builder)
    {
        builder.HasKey(comment => comment.Id);

        builder.Property(comment => comment.UserId)
            .IsRequired();

        builder.Property(comment => comment.PostId)
            .IsRequired();

        builder.Property(comment => comment.Text)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(comment => comment.CreatedAt)
            .IsRequired();

        builder.ToTable("Comments");
    }
}