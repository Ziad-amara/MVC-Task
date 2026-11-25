using System.ComponentModel.DataAnnotations;

namespace MVC.DAL.Entities
{
    public class Appointment : BaseEntity
    {
        [Required(ErrorMessage = "Patient ID is required")]
        public int PatientId { get; set; }
        [Required(ErrorMessage = "Doctor ID is required")]
        public int DoctorId { get; set; }
        [Required(ErrorMessage = "Appointment date is required")]
        public DateTime AppointmentDate { get; set; }

        // Relations

        public Patient? Patient {get; set;}
        public Doctor? Doctor {get; set;}
    }
}