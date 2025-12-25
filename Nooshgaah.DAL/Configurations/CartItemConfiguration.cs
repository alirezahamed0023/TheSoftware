using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.DAL.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId)
                  .IsRequired();

            builder.Property(x => x.ProductId)
                  .IsRequired();

            builder.Property(x => x.Quantity)
                  .IsRequired();

            builder.HasOne(x => x.Product)
                  .WithOne()                     
                  .HasForeignKey<CartItem>(x => x.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.UserId, x.ProductId })
                  .IsUnique();
        }
    }
}
