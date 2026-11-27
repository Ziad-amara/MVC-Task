using MVC.BlL.Interfaces;
using MVC.DAL.Data;
using MVC.DAL.Entities;

namespace MVC.BlL.Implementations
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext context) : base (context)
        {

        }
        
    }
}