using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.Domain.Entities;
using OrderService.Domain.Entities.CartEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Configurations.CartConfiguration
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);

            builder.HasIndex(c => c.UserId)
                .IsUnique();

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.HasMany(c => c.CartItems)
                .WithOne(c => c.Cart)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
