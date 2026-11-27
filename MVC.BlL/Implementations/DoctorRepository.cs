using MVC.BlL.Interfaces;
using MVC.DAL.Data;
using MVC.DAL.Entities;

namespace MVC.BlL.Implementations
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ApplicationDbContext context) : base (context)
        {

        }
        
    }
}