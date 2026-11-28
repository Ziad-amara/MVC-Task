using BlL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MVC.PL.Utilities;
using MVC.PL.ViewModels;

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
        public async Task<IActionResult> Create(PatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Image is not null && !DocumentSettings.IsImage(model.Image))
            {
                ModelState.AddModelError(nameof(model.Image), "Only image files are allowed.");
                return View(model);
            }

            var imageName = model.Image is null
                ? DocumentSettings.DefaultImageName
                : DocumentSettings.UploadFile(model.Image, DocumentSettings.ImageFolderName);

            var patient = new Patient
            {
                Name = model.Name,
                Age = model.Age,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth,
                ImageName = imageName
            };

            var result = await _patientService.CreateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                if (model.Image is not null)
                    DocumentSettings.DeleteFile(imageName, DocumentSettings.ImageFolderName);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
            => await GetPatientEntityViewAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.GetByIdAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(new PatientViewModel
            {
                Id = result.Data.Id,
                Name = result.Data.Name,
                Age = result.Data.Age,
                Email = result.Data.Email,
                DateOfBirth = result.Data.DateOfBirth,
                ImageName = result.Data.ImageName
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, PatientViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            if (model.Image is not null && !DocumentSettings.IsImage(model.Image))
            {
                ModelState.AddModelError(nameof(model.Image), "Only image files are allowed.");
                return View(model);
            }

            var existingResult = await _patientService.GetByIdAsync(id);
            if (!existingResult.Successeded || existingResult.Data is null)
                return NotFound();

            var existing = existingResult.Data;
            var oldImageName = existing.ImageName;
            var imageName = oldImageName ?? DocumentSettings.DefaultImageName;
            var hasNewImage = model.Image is not null;

            if (hasNewImage)
                imageName = DocumentSettings.UploadFile(model.Image!, DocumentSettings.ImageFolderName);

            var patient = new Patient
            {
                Id = existing.Id,
                Name = model.Name,
                Age = model.Age,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth,
                ImageName = imageName
            };

            var result = await _patientService.UpdateAsync(patient);

            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                if (hasNewImage)
                    DocumentSettings.DeleteFile(imageName, DocumentSettings.ImageFolderName);

                return View(model);
            }

            if (hasNewImage && !string.IsNullOrWhiteSpace(oldImageName) &&
                oldImageName != DocumentSettings.DefaultImageName)
                DocumentSettings.DeleteFile(oldImageName, DocumentSettings.ImageFolderName);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
           => await GetPatientEntityViewAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _patientService.DeleteAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(result.Data.ImageName) &&
                result.Data.ImageName != DocumentSettings.DefaultImageName)
                DocumentSettings.DeleteFile(result.Data.ImageName, DocumentSettings.ImageFolderName);

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> GetPatientEntityViewAsync(int? id, string viewName)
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
