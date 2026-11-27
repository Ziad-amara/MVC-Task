using BlL.Interfaces;
using MVC.DAL.Entities;

namespace MVC.BlL.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAllWithDetailsAsync();
        Task<Appointment?> GetByIdWithDetailsAsync(int id);
    }
}