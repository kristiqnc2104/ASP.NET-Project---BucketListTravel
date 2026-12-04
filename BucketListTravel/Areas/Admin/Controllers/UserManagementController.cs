using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BucketListTravel.Areas.Admin.Controllers
{
    public class UserManagementController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public UserManagementController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? currentUserId = GetCurrentUserId();
            var users = await _adminService.GetAllUsersAsync();

            var viewModels = users.Select(u => new AdminUserListItemViewModel
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                IsAdministrator = u.IsAdministrator,
                IsCurrentUser = u.Id == currentUserId,
                CreatedDestinationsCount = u.CreatedDestinationsCount,
                ReviewsCount = u.ReviewsCount,
                BucketListCount = u.BucketListCount
            });

            return View(viewModels);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAdmin(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest();
            }

            string? currentUserId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId))
            {
                return Challenge();
            }

            var (success, errorMessage) = await _adminService.ToggleAdminRoleAsync(userId, currentUserId);
            if (!success)
            {
                if (errorMessage != null)
                {
                    TempData["AdminErrorMessage"] = errorMessage;
                    return RedirectToAction(nameof(Index));
                }

                return NotFound();
            }

            TempData["AdminSuccessMessage"] = "User role was updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}

