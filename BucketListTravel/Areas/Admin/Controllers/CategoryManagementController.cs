using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.Areas.Admin.Controllers
{
    public class CategoryManagementController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public CategoryManagementController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await BuildIndexViewModelAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryViewModel viewModel)
        {
            if (!string.IsNullOrWhiteSpace(viewModel.Name))
            {
                if (viewModel.Name.Trim().Length < CategoryNameMinLength)
                {
                    ModelState.AddModelError(nameof(viewModel.Name), "Category name must contain at least 2 non-whitespace characters.");
                }
                else if (await _adminService.CategoryNameExistsAsync(viewModel.Name))
                {
                    ModelState.AddModelError(nameof(viewModel.Name), ViewModelCategoryAlreadyExistsErrorMessage);
                }
            }

            if (!ModelState.IsValid)
            {
                return View(nameof(Index), await BuildIndexViewModelAsync(viewModel));
            }

            bool created = await _adminService.CreateCategoryAsync(viewModel.Name);
            if (!created)
            {
                return BadRequest();
            }

            TempData["AdminSuccessMessage"] = $"Category '{viewModel.Name.Trim()}' was created.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var category = await _adminService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var viewModel = new EditCategoryViewModel
            {
                Id = category.Id,
                Name = category.Name
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCategoryViewModel viewModel)
        {
            if (viewModel.Id <= 0)
            {
                return BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Name))
            {
                if (viewModel.Name.Trim().Length < CategoryNameMinLength)
                {
                    ModelState.AddModelError(nameof(viewModel.Name), "Category name must contain at least 2 non-whitespace characters.");
                }
                else if (await _adminService.CategoryNameExistsAsync(viewModel.Name, viewModel.Id))
                {
                    ModelState.AddModelError(nameof(viewModel.Name), ViewModelCategoryAlreadyExistsErrorMessage);
                }
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            bool updated = await _adminService.UpdateCategoryAsync(viewModel.Id, viewModel.Name);
            if (!updated)
            {
                return NotFound();
            }

            TempData["AdminSuccessMessage"] = $"Category '{viewModel.Name.Trim()}' was updated.";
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

            var (success, errorMessage) = await _adminService.DeleteCategoryAsync(id);
            if (!success)
            {
                if (errorMessage != null)
                {
                    TempData["AdminErrorMessage"] = errorMessage;
                    return RedirectToAction(nameof(Index));
                }

                return NotFound();
            }

            TempData["AdminSuccessMessage"] = "Category was deleted.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<AdminCategoriesIndexViewModel> BuildIndexViewModelAsync(CreateCategoryViewModel? newCategory = null)
        {
            var categories = await _adminService.GetAllCategoriesWithCountsAsync();

            return new AdminCategoriesIndexViewModel
            {
                Categories = categories.Select(c => new AdminCategoryListItemViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    ActiveDestinationsCount = c.ActiveDestinationsCount,
                    TotalDestinationsCount = c.TotalDestinationsCount
                }),
                NewCategory = newCategory ?? new CreateCategoryViewModel()
            };
        }
    }
}

