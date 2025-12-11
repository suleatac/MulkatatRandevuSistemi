using App.Repository.AppointmentItems;
using App.Repository.RoleItems;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace App.Repository.UserItems
{
    [Index(nameof(Name), nameof(Username))]
    [Index(nameof(Email))]
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Surname { get; set; } = default!;
        public string? Email { get; set; }
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public int RoleId { get; set; } = default!;
        public Role? Role { get; set; } 
        public List<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
    }
}
