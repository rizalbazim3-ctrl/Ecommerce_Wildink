using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProductService.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            //key
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Title).IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Author)
                .IsRequired().HasMaxLength(150);

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(p => p.Price)
                .IsRequired()
                .HasPrecision(10,2);

            builder.Property(p => p.Rating)
                .IsRequired()
                .HasPrecision(3,2);

            builder.Property(p => p.Stock)
                .IsRequired();

            builder.Property(p => p.Pages)
                .IsRequired();

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(p => p.ImageUrl)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(p => p.IsBestSeller)
                .IsRequired();

            builder.Property(p => p.IsDeleted)
                .IsRequired();

            builder.Property(p => p.CreatedAt)
                .IsRequired();

        }
    }
}
