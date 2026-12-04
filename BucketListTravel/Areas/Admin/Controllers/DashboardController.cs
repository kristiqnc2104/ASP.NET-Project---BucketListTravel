using BucketListTravel.Services.DTOs.Admin;
using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;

namespace BucketListTravel.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly IAdminService _adminService;

        public DashboardController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            AdminDashboardStatsDto stats = await _adminService.GetDashboardStatsAsync();

            var viewModel = new AdminDashboardViewModel
            {
                TotalUsers = stats.TotalUsers,
                ActiveDestinations = stats.ActiveDestinations,
                DeletedDestinations = stats.DeletedDestinations,
                TotalCategories = stats.TotalCategories,
                TotalBucketListSaves = stats.TotalBucketListSaves,
                ActiveReviews = stats.ActiveReviews,
                DeletedReviews = stats.DeletedReviews,
                TopSavedDestinations = stats.TopSavedDestinations.Select(d => new TopDestinationStatViewModel
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    CategoryName = d.CategoryName,
                    BucketListCount = d.BucketListCount,
                    AverageRating = Math.Round(d.AverageRating, 1)
                })
            };

            return View(viewModel);
        }
    }
}

