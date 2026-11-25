using System.ComponentModel.DataAnnotations;

namespace MVC.DAL.Entities
{
    public class Patient : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Age is required")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; } = string.Empty;
        public string? ImageName { get; set; }
        public DateTime DateOfBirth { get; set; }

        // NAV prop
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}