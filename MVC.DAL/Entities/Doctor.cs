using System.ComponentModel.DataAnnotations;

namespace MVC.DAL.Entities
{
    public class Doctor : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Specialization is required")]
        public string Specialization { get; set; } = string.Empty;
        public string? ImageName { get; set; }
        [Required(ErrorMessage = "Phone is required")]
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
        
        // NAV prop
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}