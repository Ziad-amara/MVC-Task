using MVC.BlL.Interfaces;
using MVC.DAL.Data;
using MVC.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace MVC.BlL.Implementations
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext context) : base (context)
        {

        }

        public async Task<IEnumerable<Appointment>> GetAllWithDetailsAsync()
            => await _dbSet
                .Include(appointment => appointment.Patient)
                .Include(appointment => appointment.Doctor)
                .ToListAsync();

        public async Task<Appointment?> GetByIdWithDetailsAsync(int id)
            => await _dbSet
                .Include(appointment => appointment.Patient)
                .Include(appointment => appointment.Doctor)
                .FirstOrDefaultAsync(appointment => appointment.Id == id);
    }
}