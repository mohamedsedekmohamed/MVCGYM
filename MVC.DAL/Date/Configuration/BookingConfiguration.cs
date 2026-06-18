using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Configuration
{
    internal class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt).
                HasColumnName("BookingDate")
                .HasDefaultValueSql("GETDATE()");

            builder.HasKey(x => new { x.MemberId, x.SeasonId });

        }
    }
}
