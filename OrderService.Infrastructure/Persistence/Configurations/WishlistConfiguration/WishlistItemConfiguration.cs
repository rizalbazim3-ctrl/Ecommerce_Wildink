using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderService.Domain.Entities.WishlistEntities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Infrastructure.Persistence.Configurations.Wishlist
{
    public class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
    {
        public void Configure(EntityTypeBuilder<WishlistItem> builder)
        {
            builder.HasKey(w => w.Id);

            builder.HasIndex(w => new { w.WishlistId, w.ProductId })
                .IsUnique();

            builder.HasOne(w => w.Wishlist)
                .WithMany(w => w.WishlistItems)
                .HasForeignKey(w => w.WishlistId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
