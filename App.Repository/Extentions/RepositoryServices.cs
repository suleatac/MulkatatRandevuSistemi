using App.Repository.AppointmentItems;
using App.Repository.UnitOfWorkItems;
using App.Repository.UserItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App.Repository.Extentions
{
    public static class RepositoryServices
    {
        public static IServiceCollection AddRepositoryExtentions(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(
                (serviceProvider, options) => {

                    var ConnectionToString = configuration.GetSection(ConnectionToStringOption.Key).Get<ConnectionToStringOption>();

                    options.UseSqlServer(ConnectionToString!.SqlServer, assemblyAction => {
                        assemblyAction.MigrationsAssembly(typeof(RepositoryAssembly).Assembly.FullName);

                    });

                });



            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
