using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Nooshgaah.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Nooshgaah.DAL.Configurations
{
    public class OTPCodeConfiguration : IEntityTypeConfiguration<OTPCode>
    {
        public void Configure(EntityTypeBuilder<OTPCode> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.PhoneNumber)
                .IsRequired();

            builder.Property(u => u.ExpireAt)
               .IsRequired();

            builder.Property(u => u.Code)
               .IsRequired();
        }
    }
}
