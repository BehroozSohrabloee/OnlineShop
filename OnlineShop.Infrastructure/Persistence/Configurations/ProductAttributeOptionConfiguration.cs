
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Infrastructure.Persistence.Configurations;

public class ProductAttributeOptionConfiguration
    : IEntityTypeConfiguration<ProductAttributeOption>
{
    public void Configure(EntityTypeBuilder<ProductAttributeOption> builder)
    {
        builder.ToTable("ProductAttributeOptions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.DisplayName)
            .HasMaxLength(200);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => new
        {
            x.ProductAttributeId,
            x.Value
        }).IsUnique();

        // Composite alternate key
        // Used by attribute value tables to guarantee
        // that the selected option belongs to the same attribute.
        builder.HasAlternateKey(x => new
        {
            x.Id,
            x.ProductAttributeId
        });

        builder.HasOne(x => x.ProductAttribute)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.ProductAttributeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
