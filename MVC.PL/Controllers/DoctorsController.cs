using BlL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MVC.PL.Controllers
{
    public class DoctorsController : Controller
    {
        private const int PageSize = 10;
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _doctorService.GetAllAsync(pageIndex, PageSize);
            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return View(doctor);

            var result = await _doctorService.CreateAsync(doctor);
            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create the doctor.");
                return View(doctor);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await GetDoctorViewAsync(id, nameof(Details));

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
            => await GetDoctorViewAsync(id, nameof(Edit));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (id != doctor.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _doctorService.UpdateAsync(doctor);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(doctor);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
            => await GetDoctorViewAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.DeleteAsync(id.Value);
            if (!result.Successeded)
            {
                var doctorResult = await _doctorService.GetByIdAsync(id.Value);
                if (!doctorResult.Successeded || doctorResult.Data is null)
                    return NotFound();

                ModelState.AddModelError(string.Empty, result.Error!);
                return View(nameof(Delete), doctorResult.Data);
            }

            if (result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> GetDoctorViewAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.GetByIdAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
