using App.Services.AppointmentsServiceItems;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App.Services.Extentions
{
    public static class ServicesExtentions
    {
        public static IServiceCollection AddServicesExtentions(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<IAppointmentService, AppointmentService>();


            return services;
        }
    }
}
