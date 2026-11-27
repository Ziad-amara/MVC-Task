using BlL.Models;
using BlL.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using MVC.BlL.Interfaces;
using MVC.DAL.Entities;

namespace BlL.Services.Repositories
{
    public class PatientServices : IPatientService
    {

        private readonly IUnitOfWork _unitOfWork;
        public PatientServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        } 
        public async Task<Result<Patient>> CreateAsync(Patient patient)
        {
            await _unitOfWork.Patients.CreateAsync(patient);
            await _unitOfWork.SaveChangesAsync();
            return Result<Patient>.Success(patient);

        }

        public async Task<Result<Patient>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if(!result.Successeded || result.Data is null)
            return result;

            _unitOfWork.Patients.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<Result<PaginatedList<Patient>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var patients = await _unitOfWork.Patients.GetAllAsync();
            var paginatedList = PaginatedList<Patient>.Create(patients,pageIndex,pageSize);
            return Result<PaginatedList<Patient>>.Success(paginatedList);
        }

        public async Task<Result<Patient>> GetByIdAsync(int id)
        {
            var patient = await _unitOfWork.Patients.GetByIdAsync(id);

            return patient is null ? Result<Patient>.Failure("Patient is nou found.") : Result<Patient>.Success(patient);
        }

        public async Task<Result<Patient>> UpdateAsync(Patient patient)
        {
            _unitOfWork.Patients.Update(patient);
            await _unitOfWork.SaveChangesAsync();

            return Result<Patient>.Success(patient);
        }
    }
}