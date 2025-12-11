
using App.Repository.UserItems;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.AppointmentItems
{
    public class Appointment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime AppointmentCreatedDate { get; set; }
        public DateTime AppointmentDate { get; set; }
        public User? User { get; set; }
        public bool AppointmentState { get; set; }
    }
}
