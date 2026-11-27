using BlL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MVC.PL.Controllers
{
    public class AppointmentsController : Controller
    {
        private const int PageSize = 10;
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _appointmentService.GetAllAsync(pageIndex, PageSize);
            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync(appointment.PatientId, appointment.DoctorId);
                return View(appointment);
            }

            var result = await _appointmentService.CreateAsync(appointment);
            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create the appointment.");
                await LoadLookupsAsync(appointment.PatientId, appointment.DoctorId);
                return View(appointment);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await GetAppointmentViewAsync(id, nameof(Details));

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.GetByIdAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            await LoadLookupsAsync(result.Data.PatientId, result.Data.DoctorId);
            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _appointmentService.UpdateAsync(appointment);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            await LoadLookupsAsync(appointment.PatientId, appointment.DoctorId);
            return View(appointment);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await GetAppointmentViewAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.DeleteAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }


        private async Task<IActionResult> GetAppointmentViewAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.GetByIdAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }

        private async Task LoadLookupsAsync(int? patientId = null, int? doctorId = null)
        {
            var patients = await _appointmentService.GetPatientsAsync();
            var doctors = await _appointmentService.GetDoctorsAsync();

            ViewBag.Patients = new SelectList(
                patients.Data ?? Enumerable.Empty<Patient>(),
                nameof(Patient.Id),
                nameof(Patient.Name),
                patientId);
            ViewBag.Doctors = new SelectList(
                doctors.Data ?? Enumerable.Empty<Doctor>(),
                nameof(Doctor.Id),
                nameof(Doctor.Name),
                doctorId);
        }
    }
}
