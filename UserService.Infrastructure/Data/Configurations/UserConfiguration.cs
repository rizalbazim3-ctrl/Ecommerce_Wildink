using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            //Id
            builder.HasKey(u => u.Id);
            //Name
            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(100);
            //Email
            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);
            builder.HasIndex(u => u.Email)
                .IsUnique();
            //phone
            builder.Property(u => u.Phone)
                .IsRequired()
                .HasMaxLength(15);
            //password
            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);
            //Role
            builder.Property(u => u.Role)
                .IsRequired().HasMaxLength(20);
            //status
            builder.Property(u => u.Status).IsRequired();
            //createdby
            builder.Property(u => u.CreatedAt).IsRequired();
            //Updatedat
            builder.Property(u => u.UpdatedAt).IsRequired(false);

        }
    }
}
