namespace MVC.BlL.Interfaces
{
    public interface IUnitOfWork
    {

        IPatientRepository Patients {get;}
        IDoctorRepository Doctors {get;}
        IAppointmentRepository Appointments {get;}

        Task<int> SaveChangesAsync();
    }
}