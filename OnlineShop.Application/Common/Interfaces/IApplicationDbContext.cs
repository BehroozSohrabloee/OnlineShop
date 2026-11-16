
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Category> Categories { get; }

    DbSet<Product> Products { get; }

    DbSet<ProductVariant> ProductVariants { get; }

    DbSet<ProductImage> ProductImages { get; }

    DbSet<ProductAttribute> ProductAttributes { get; }

    DbSet<ProductAttributeOption> ProductAttributeOptions { get; }

    DbSet<ProductAttributeValue> ProductAttributeValues { get; }

    DbSet<ProductVariantAttributeValue> ProductVariantAttributeValues { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    DatabaseFacade Database { get; }
}
