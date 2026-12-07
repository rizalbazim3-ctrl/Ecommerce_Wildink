using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.Domain.Entities.CartEntities;
using OrderService.Domain.Entities.WishlistEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Configurations.WishlistConfiguration
{
    public class WishlistConfiguration : IEntityTypeConfiguration<OrderService.Domain.Entities.WishlistEntities.Wishlist>
    {
        public void Configure(EntityTypeBuilder<OrderService.Domain.Entities.WishlistEntities.Wishlist> builder)
        {
            builder.HasKey(w => w.Id);

            builder.HasIndex(w => w.UserId)
                .IsUnique();

            builder.Property(w => w.CreatedAt)
                .IsRequired();

            builder.HasMany(w => w.WishlistItems)
                .WithOne(w => w.Wishlist)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
