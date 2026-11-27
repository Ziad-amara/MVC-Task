using BlL.Models;
using BlL.Services.Interfaces;
using MVC.BlL.Interfaces;
using MVC.DAL.Entities;

namespace BlL.Services.Repositories
{
    public class AppointmentServices : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Appointment>> CreateAsync(Appointment appointment)
        {
            if (await _unitOfWork.Patients.GetByIdAsync(appointment.PatientId) is null)
                return Result<Appointment>.Failure("Patient was not found.");

            if (await _unitOfWork.Doctors.GetByIdAsync(appointment.DoctorId) is null)
                return Result<Appointment>.Failure("Doctor was not found.");

            await _unitOfWork.Appointments.CreateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(appointment);
        }

        public async Task<Result<Appointment>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);
            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Appointments.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Appointment>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var appointments = await _unitOfWork.Appointments.GetAllWithDetailsAsync();
            return Result<PaginatedList<Appointment>>.Success(
                PaginatedList<Appointment>.Create(appointments, pageIndex, pageSize));
        }

        public async Task<Result<Appointment>> GetByIdAsync(int id)
        {
            var appointment = await _unitOfWork.Appointments.GetByIdWithDetailsAsync(id);
            return appointment is null
                ? Result<Appointment>.Failure("Appointment was not found.")
                : Result<Appointment>.Success(appointment);
        }

        public async Task<Result<IEnumerable<Doctor>>> GetDoctorsAsync()
            => Result<IEnumerable<Doctor>>.Success(await _unitOfWork.Doctors.GetAllAsync());

        public async Task<Result<IEnumerable<Patient>>> GetPatientsAsync()
            => Result<IEnumerable<Patient>>.Success(await _unitOfWork.Patients.GetAllAsync());

        public async Task<Result<Appointment>> UpdateAsync(Appointment appointment)
        {
            var existing = await _unitOfWork.Appointments.GetByIdAsync(appointment.Id);
            if (existing is null)
                return Result<Appointment>.Failure("Appointment was not found.");

            if (await _unitOfWork.Patients.GetByIdAsync(appointment.PatientId) is null)
                return Result<Appointment>.Failure("Patient was not found.");

            if (await _unitOfWork.Doctors.GetByIdAsync(appointment.DoctorId) is null)
                return Result<Appointment>.Failure("Doctor was not found.");

            existing.PatientId = appointment.PatientId;
            existing.DoctorId = appointment.DoctorId;
            existing.AppointmentDate = appointment.AppointmentDate;

            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(existing);
        }
    }
}
