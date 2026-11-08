
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastructure.Persistence.Configurations;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants", table =>
        {
            table.HasCheckConstraint("CK_ProductVariants_StockQuantity", "[StockQuantity] >= 0");

            table.HasCheckConstraint("CK_ProductVariants_Price", "[Price] >= 0");

            table.HasCheckConstraint("CK_ProductVariants_DiscountPrice", "[DiscountPrice] IS NULL OR " + "([DiscountPrice] >= 0 AND [DiscountPrice] < [Price])");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SKU)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Name)
            .HasMaxLength(150);

        builder.Property(x => x.Price)
            .HasPrecision(18, 2);

        builder.Property(x => x.DiscountPrice)
            .HasPrecision(18, 2);

        builder.Property(x => x.StockQuantity)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.IsDefault)
            .HasDefaultValue(false);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        // Unique SKU
        builder.HasIndex(x => x.SKU)
            .IsUnique();

        builder.HasIndex(x => x.ProductId);

        builder.HasIndex(x => x.ProductId)
    .IsUnique()
    .HasFilter("[IsDefault] = 1");

        // Composite alternate key
        // Used to ensure ProductImage belongs to the same Product.
        builder.HasAlternateKey(x => new
        {
            x.Id,
            x.ProductId
        });

        builder.HasOne(x => x.Product)
            .WithMany(x => x.Variants)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
