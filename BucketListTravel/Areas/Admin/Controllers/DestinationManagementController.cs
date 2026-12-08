using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.Admin;
using BucketListTravel.ViewModels.Destinations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.Areas.Admin.Controllers
{
    public class DestinationManagementController : AdminBaseController
    {
        private readonly IAdminService _adminService;
        private readonly IDestinationService _destinationService;

        public DestinationManagementController(
            IAdminService adminService,
            IDestinationService destinationService)
        {
            _adminService = adminService;
            _destinationService = destinationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var destinations = await _adminService.GetAllDestinationsWithDeletedAsync();

            var viewModels = destinations.Select(d => new AdminDestinationListItemViewModel
            {
                Id = d.Id,
                Name = d.Name,
                Country = d.Country,
                CategoryName = d.CategoryName,
                OwnerDisplay = d.OwnerName ?? "Catalog (Seeded)",
                IsDeleted = d.IsDeleted,
                ReviewsCount = d.ReviewsCount,
                BucketListCount = d.BucketListCount
            });

            return View(viewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            DestinationForEditDto? destination = await _adminService.GetDestinationForAdminEditAsync(id);
            if (destination == null)
            {
                return NotFound();
            }

            var categories = await _destinationService.GetAllCategoriesAsync();

            var viewModel = new EditDestinationViewModel
            {
                Id = destination.Id,
                Name = destination.Name,
                Country = destination.Country,
                Description = destination.Description,
                ImageUrl = destination.ImageUrl,
                CategoryId = destination.CategoryId,
                Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditDestinationViewModel viewModel)
        {
            if (viewModel.Id <= 0)
            {
                return BadRequest();
            }

            if (viewModel.CategoryId > 0 && !await _destinationService.CategoryExistsAsync(viewModel.CategoryId))
            {
                ModelState.AddModelError(nameof(viewModel.CategoryId), ViewModelDestinationCategoryNotFoundErrorMessage);
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Name) &&
                !string.IsNullOrWhiteSpace(viewModel.Country) &&
                await _destinationService.DestinationExistsAsync(viewModel.Name, viewModel.Country, viewModel.Id))
            {
                ModelState.AddModelError(nameof(viewModel.Name), ViewModelDestinationAlreadyExistsErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                var categories = await _destinationService.GetAllCategoriesAsync();
                viewModel.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                });

                return View(viewModel);
            }

            var updateDto = new UpdateDestinationDto
            {
                Id = viewModel.Id,
                Name = viewModel.Name,
                Country = viewModel.Country,
                Description = viewModel.Description,
                ImageUrl = viewModel.ImageUrl,
                CategoryId = viewModel.CategoryId
            };

            bool updated = await _adminService.UpdateDestinationAsAdminAsync(updateDto);
            if (!updated)
            {
                return NotFound();
            }

            TempData["AdminSuccessMessage"] = $"Destination '{viewModel.Name}' was updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            bool deleted = await _adminService.SoftDeleteDestinationAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["AdminSuccessMessage"] = "Destination was soft-deleted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            bool restored = await _adminService.RestoreDestinationAsync(id);
            if (!restored)
            {
                TempData["AdminErrorMessage"] = "Could not restore this destination (an active destination with the same name and country may already exist).";
                return RedirectToAction(nameof(Index));
            }

            TempData["AdminSuccessMessage"] = "Destination was restored.";
            return RedirectToAction(nameof(Index));
        }
    }
}

