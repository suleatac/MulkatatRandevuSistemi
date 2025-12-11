using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.AppointmentItems
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
           builder.HasKey(x=> x.Id);
            builder.Property(x => x.AppointmentCreatedDate).IsRequired();
            builder.Property(x=>x.AppointmentDate).IsRequired();
        }
    }
}
