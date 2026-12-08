using BucketListTravel.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using BucketListTravel.Services.DTOs;
using BucketListTravel.ViewModels.Reviews;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;
using static BucketListTravel.Common.RoleConstants;


namespace BucketListTravel.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int destinationId)
        {
            if (destinationId <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            string? destinationName = await _reviewService
                .GetDestinationNameForCreateAsync(destinationId, userId);

            if (string.IsNullOrWhiteSpace(destinationName))
            {
                if (await _reviewService.HasUserReviewedAsync(destinationId, userId))
                {
                    return RedirectToAction(nameof(DestinationController.Details), "Destination",
                        new { id = destinationId });
                }

                return NotFound();
            }

            CreateReviewViewModel reviewViewModel = new CreateReviewViewModel
            {
                DestinationId = destinationId,
                DestinationName = destinationName
            };

            return View(reviewViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewViewModel viewModel)
        {
            if (viewModel.DestinationId <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Comment) &&
                viewModel.Comment.Trim().Length < ReviewCommentMinLength)
            {
                ModelState.AddModelError(nameof(viewModel.Comment), ViewModelReviewCommentWhitespaceErrorMessage);
            }

            if (await _reviewService.HasUserReviewedAsync(viewModel.DestinationId, userId))
            {
                ModelState.AddModelError(string.Empty, ViewModelReviewAlreadyExistsErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            CreateReviewDto dto = new CreateReviewDto
            {
                DestinationId = viewModel.DestinationId,
                Rating = viewModel.Rating,
                Comment = viewModel.Comment
            };

            bool isCreated = await _reviewService.CreateAsync(dto, userId);

            if (!isCreated)
            {
                return BadRequest();
            }

            return RedirectToAction(nameof(DestinationController.Details), "Destination",
                new { id = viewModel.DestinationId });
        }



        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            ReviewForEditDto? reviewDto = await _reviewService.GetForEditAsync(id, userId);

            if (reviewDto == null)
            {
                return NotFound();
            }

            EditReviewViewModel viewModel = new EditReviewViewModel
            {
                Id = reviewDto.Id,
                DestinationId = reviewDto.DestinationId,
                DestinationName = reviewDto.DestinationName,
                Rating = reviewDto.Rating,
                Comment = reviewDto.Comment
            };

            return View(viewModel);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditReviewViewModel viewModel)
        {
            if (viewModel.Id <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (userId == null)
            {
                return Challenge();
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Comment) &&
                viewModel.Comment.Trim().Length < ReviewCommentMinLength)
            {
                ModelState.AddModelError(nameof(viewModel.Comment), ViewModelReviewCommentWhitespaceErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            UpdateReviewDto dto = new UpdateReviewDto
            {
                Id = viewModel.Id,
                Rating = viewModel.Rating,
                Comment = viewModel.Comment
            };

            int? destinationId = await _reviewService.UpdateAsync(dto, userId);

            if (destinationId == null)
            {
                return BadRequest();
            }

            return RedirectToAction(nameof(DestinationController.Details), "Destination", new { id = destinationId });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            bool isAdmin = User.IsInRole(AdministratorRoleName);
            int? destinationId = await _reviewService.DeleteAsync(id, userId, isAdmin);

            if (destinationId == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(DestinationController.Details), "Destination", new { id = destinationId });
        }
    }
}
