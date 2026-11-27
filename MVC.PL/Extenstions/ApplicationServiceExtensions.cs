using BlL.Implementations;
using BlL.Interfaces;
using Microsoft.EntityFrameworkCore;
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

            return services;
        }
    }
}


