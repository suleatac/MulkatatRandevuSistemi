
using App.Repository.UnitOfWorkItems;
using App.Repository.UserItems;

namespace App.Services.AppointmentsServiceItems
{
    public class AppointmentService(IUserRepository patientRepository, IUnitOfWork unitOfWork) : IAppointmentService
    {
    }
}
