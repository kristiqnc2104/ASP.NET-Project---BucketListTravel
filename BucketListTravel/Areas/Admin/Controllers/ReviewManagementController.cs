using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BucketListTravel.Areas.Admin.Controllers
{
    public class ReviewManagementController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public ReviewManagementController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var reviews = await _adminService.GetAllReviewsWithDeletedAsync();

            var viewModels = reviews.Select(r => new AdminReviewListItemViewModel
            {
                Id = r.Id,
                DestinationId = r.DestinationId,
                DestinationName = r.DestinationName,
                IsDestinationDeleted = r.IsDestinationDeleted,
                AuthorName = r.AuthorName,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedOn = r.CreatedOn.ToString("yyyy-MM-dd"),
                IsDeleted = r.IsDeleted
            });

            return View(viewModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            bool deleted = await _adminService.SoftDeleteReviewAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            TempData["AdminSuccessMessage"] = "Review was soft-deleted.";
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

            bool restored = await _adminService.RestoreReviewAsync(id);
            if (!restored)
            {
                TempData["AdminErrorMessage"] = "Could not restore this review (the author may already have another active review for this destination).";
                return RedirectToAction(nameof(Index));
            }

            TempData["AdminSuccessMessage"] = "Review was restored.";
            return RedirectToAction(nameof(Index));
        }
    }
}

