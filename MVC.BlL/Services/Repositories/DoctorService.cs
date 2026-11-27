using BlL.Models;
using BlL.Services.Interfaces;
using MVC.BlL.Interfaces;
using MVC.DAL.Entities;

namespace BlL.Services.Repositories
{
    public class DoctorServices : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Doctor>> CreateAsync(Doctor doctor)
        {
            await _unitOfWork.Doctors.CreateAsync(doctor);
            await _unitOfWork.SaveChangesAsync();
            return Result<Doctor>.Success(doctor);
        }

        public async Task<Result<Doctor>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);
            if (!result.Successeded || result.Data is null)
                return result;

            var appointments = await _unitOfWork.Appointments.GetAllAsync();
            if (appointments.Any(appointment => appointment.DoctorId == id))
                return Result<Doctor>.Failure("Doctor cannot be deleted while appointments exist.");

            _unitOfWork.Doctors.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Doctor>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var doctors = await _unitOfWork.Doctors.GetAllAsync();
            return Result<PaginatedList<Doctor>>.Success(
                PaginatedList<Doctor>.Create(doctors, pageIndex, pageSize));
        }

        public async Task<Result<Doctor>> GetByIdAsync(int id)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);
            return doctor is null
                ? Result<Doctor>.Failure("Doctor was not found.")
                : Result<Doctor>.Success(doctor);
        }

        public async Task<Result<Doctor>> UpdateAsync(Doctor doctor)
        {
            var existing = await _unitOfWork.Doctors.GetByIdAsync(doctor.Id);
            if (existing is null)
                return Result<Doctor>.Failure("Doctor was not found.");

            existing.Name = doctor.Name;
            existing.Specialization = doctor.Specialization;
            existing.Phone = doctor.Phone;
            existing.ImageName = doctor.ImageName;
            existing.IsActive = doctor.IsActive;

            await _unitOfWork.SaveChangesAsync();
            return Result<Doctor>.Success(existing);
        }
    }
}
