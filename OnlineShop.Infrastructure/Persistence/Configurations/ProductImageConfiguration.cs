
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastructure.Persistence.Configurations;

public class ProductImageConfiguration
    : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable("ProductImages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ImageUrl)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(x => x.AltText)
            .HasMaxLength(250);

        builder.Property(x => x.IsPrimary)
            .HasDefaultValue(false);

        builder.HasIndex(x => x.ProductId);

        builder.HasIndex(x => x.ProductVariantId);

        // Product Relationship
        builder.HasOne(x => x.Product)
            .WithMany(x => x.Images)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Variant Relationship
        // Composite FK guarantees that the Variant belongs
        // to the same Product referenced by ProductImage.
        builder.HasOne(x => x.ProductVariant)
            .WithMany(x => x.Images)
            .HasForeignKey(x => new
            {
                x.ProductVariantId,
                x.ProductId
            })
            .HasPrincipalKey(x => new
            {
                x.Id,
                x.ProductId
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
