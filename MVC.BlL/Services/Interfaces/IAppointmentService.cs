using BlL.Models;
using MVC.DAL.Entities;

namespace BlL.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<Result<PaginatedList<Appointment>>> GetAllAsync(int pageIndex, int pageSize);
        Task<Result<Appointment>> GetByIdAsync(int id);
        Task<Result<Appointment>> CreateAsync(Appointment appointment);
        Task<Result<Appointment>> UpdateAsync(Appointment appointment);
        Task<Result<Appointment>> DeleteAsync(int id);
        Task<Result<IEnumerable<Patient>>> GetPatientsAsync();
        Task<Result<IEnumerable<Doctor>>> GetDoctorsAsync();
    }
}
