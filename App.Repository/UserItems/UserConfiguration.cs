using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.UserItems
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
           builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(128);
            builder.Property(x => x.Surname).IsRequired().HasMaxLength(128);
            builder.Property(x => x.RoleId).IsRequired();
            builder.Property(x=> x.Username).IsRequired();
            builder.Property(x => x.Password).IsRequired();
        }
    }
}
