using BlL.Implementations;
using BlL.Interfaces;
using BlL.Services.Interfaces;
using BlL.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using MVC.BlL.Interfaces;
using MVC.DAL.Data;

namespace MVC.PL.Extenstions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });
            
            services.AddScoped<IUnitOfWork,UnitOfWork>();
            services.AddScoped<IPatientService,PatientServices>();
            services.AddScoped<IDoctorService, DoctorServices>();
            services.AddScoped<IAppointmentService, AppointmentServices>();
            return services;
        }
    }
}


