
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastructure.Persistence.Configurations;

public class ProductAttributeValueConfiguration
    : IEntityTypeConfiguration<ProductAttributeValue>
{
    public void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
    {
        builder.ToTable("ProductAttributeValues", table =>
        {
            table.HasCheckConstraint(
                "CK_ProductAttributeValues_OptionOrCustom",
                """
                (
                    [ProductAttributeOptionId] IS NOT NULL
                    AND [CustomValue] IS NULL
                )
                OR
                (
                    [ProductAttributeOptionId] IS NULL
                    AND [CustomValue] IS NOT NULL
                    AND LEN(LTRIM(RTRIM([CustomValue]))) > 0
                )
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomValue)
            .HasMaxLength(500);

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.ProductAttributeId
        }).IsUnique();

        builder.HasOne(x => x.Product)
            .WithMany(x => x.AttributeValues)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ProductAttribute)
            .WithMany(x => x.Values)
            .HasForeignKey(x => x.ProductAttributeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProductAttributeOption)
            .WithMany(x => x.ProductAttributeValues)
            .HasForeignKey(x => new
            {
                x.ProductAttributeOptionId,
                x.ProductAttributeId
            })
            .HasPrincipalKey(x => new
            {
                x.Id,
                x.ProductAttributeId
            })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
