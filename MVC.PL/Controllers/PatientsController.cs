using BlL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MVC.PL.Controllers
{
    public class PatientsController : Controller
    {

        private const int PageSize = 10;
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        } 

        [HttpGet]
        public async Task<ActionResult> Index(int pageIndex = 1)
        {
            var result = await _patientService.GetAllAsync(pageIndex, PageSize);

            if(!result.Successeded || result.Data is null)
                return Problem(result.Error);
            

            return View(result.Data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid)
                return View(patient);

            var result = await _patientService.CreateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View(patient);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await PatientControllerHandlerAsync(id, nameof(Details));

        private async Task<IActionResult> PatientControllerHandlerAsync(int? id, string viewName)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }

    }
}
