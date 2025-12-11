using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.AppointmentItems
{
    public class AppointmentRepository(AppDbContext context):GenericRepository<Appointment>(context),IAppointmentRepository
    {
    }
}
