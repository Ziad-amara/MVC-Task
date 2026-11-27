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
