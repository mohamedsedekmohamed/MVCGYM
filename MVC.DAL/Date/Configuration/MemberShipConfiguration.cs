using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Configuration
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreatedAt).
                HasColumnName("StartDate").
                HasDefaultValueSql("GETDATE()");

        }
    }
}
