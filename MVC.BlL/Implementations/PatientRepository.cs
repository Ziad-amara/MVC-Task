using MVC.BlL.Interfaces;
using MVC.DAL.Data;
using MVC.DAL.Entities;

namespace MVC.BlL.Implementations
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        public PatientRepository(ApplicationDbContext context) : base (context)
        {

        }
        
    }
}