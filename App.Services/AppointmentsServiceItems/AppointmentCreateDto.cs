using System;
using System.Collections.Generic;
using System.Text;

namespace App.Services.AppointmentsServiceItems
{
    public record AppointmentCreateDto(int DoctorId, int UserId, DateTime AppointmentCreatedDate, DateTime AppointmentDate, bool AppointmentState);
}
