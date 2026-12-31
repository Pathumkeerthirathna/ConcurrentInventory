using ConcurrentInventory.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace ConcurrentInventory.Infrastructure.Persistence.Configurations
{
    public sealed class ProductConfiguration
    : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");

            // Primary Key
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            // SKU
            builder.Property(x => x.SKU)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.SKU)
                .IsUnique();

            // Product Name
            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            // Active Status
            builder.Property(x => x.IsActive)
                .IsRequired();
        }


    }
}
