using System;
using CleanShop.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanShop.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(p => p.Price)
               .HasColumnType("numeric(18,2)");

        builder.Property(p => p.Stock)
               .IsRequired();

        // Value Object Sku como owned type
        builder.OwnsOne(p => p.Sku, sku =>
        {
            sku.Property(s => s.Value)
               .HasColumnName("sku")
               .IsRequired()
               .HasMaxLength(64);
            sku.HasIndex(s => s.Value).IsUnique();
        });

        builder.HasIndex(p => p.CreatedAt);
    }
}