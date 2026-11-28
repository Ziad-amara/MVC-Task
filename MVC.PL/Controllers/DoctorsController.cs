using BlL.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using MVC.PL.Utilities;
using MVC.PL.ViewModels;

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
        public async Task<IActionResult> Create(DoctorViewModel model)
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

            var doctor = new Doctor
            {
                Name = model.Name,
                Specialization = model.Specialization,
                Phone = model.Phone,
                IsActive = model.IsActive,
                ImageName = imageName
            };

            var result = await _doctorService.CreateAsync(doctor);
            if (!result.Successeded)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create the doctor.");
                if (model.Image is not null)
                    DocumentSettings.DeleteFile(imageName, DocumentSettings.ImageFolderName);

                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
            => await GetDoctorViewAsync(id, nameof(Details));

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.GetByIdAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(new DoctorViewModel
            {
                Id = result.Data.Id,
                Name = result.Data.Name,
                Specialization = result.Data.Specialization,
                Phone = result.Data.Phone,
                IsActive = result.Data.IsActive,
                ImageName = result.Data.ImageName
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DoctorViewModel model)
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

            var existingResult = await _doctorService.GetByIdAsync(id);
            if (!existingResult.Successeded || existingResult.Data is null)
                return NotFound();

            var existing = existingResult.Data;
            var oldImageName = existing.ImageName;
            var imageName = oldImageName ?? DocumentSettings.DefaultImageName;
            var hasNewImage = model.Image is not null;

            if (hasNewImage)
                imageName = DocumentSettings.UploadFile(model.Image!, DocumentSettings.ImageFolderName);

            var doctor = new Doctor
            {
                Id = existing.Id,
                Name = model.Name,
                Specialization = model.Specialization,
                Phone = model.Phone,
                IsActive = model.IsActive,
                ImageName = imageName
            };

            var result = await _doctorService.UpdateAsync(doctor);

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

            if (!string.IsNullOrWhiteSpace(result.Data.ImageName) &&
                result.Data.ImageName != DocumentSettings.DefaultImageName)
                DocumentSettings.DeleteFile(result.Data.ImageName, DocumentSettings.ImageFolderName);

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
