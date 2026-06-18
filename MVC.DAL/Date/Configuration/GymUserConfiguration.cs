using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.DAL.Date.Configuration
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_GymUser_Email",
         "Email LIKE '%_@__%.__%'");

                // حماية رقم الهاتف: يجب أن يتكون من أرقام فقط (مثال: 10 أو 11 رقم)
                // النمط: يجب أن يحتوي فقط على الأرقام من 0 إلى 9
                // هذا النمط يضمن أن الحقل لا يحتوي على أحرف أو رموز خاصة
                tb.HasCheckConstraint("CK_Phone_Numeric",
                    "Phone NOT LIKE '%[^0-9]%'");

                // يمكنك أيضاً إضافة قيد لطول الرقم إذا أردت (مثلاً 11 رقم)
                tb.HasCheckConstraint("CK_Phone_Length",
                    "LEN(Phone) = 11");
            });
        }
    }
}
