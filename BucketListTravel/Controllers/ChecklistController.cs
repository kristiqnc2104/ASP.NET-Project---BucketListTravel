using System.Security.Claims;
using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.ChecklistItems;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.Controllers
{
    [Authorize]
    public class ChecklistController : Controller
    {
        private readonly IChecklistService _checklistService;

        public ChecklistController(IChecklistService checklistService)
        {
            _checklistService = checklistService;
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpGet]
        public async Task<IActionResult> Index(int bucketListEntryId)
        {
            if (bucketListEntryId <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            BucketListChecklistDto? checklist = await _checklistService.GetChecklistAsync(bucketListEntryId, userId);

            if (checklist == null)
            {
                return NotFound();
            }

            return View(MapToIndexViewModel(checklist));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CreateChecklistItemViewModel viewModel)
        {
            if (viewModel.BucketListEntryId <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Title) &&
                viewModel.Title.Trim().Length < ChecklistItemTitleMinLength)
            {
                ModelState.AddModelError(nameof(viewModel.Title), ViewModelChecklistItemTitleWhitespaceErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                BucketListChecklistDto? checklist = await _checklistService.GetChecklistAsync(viewModel.BucketListEntryId, userId);

                if (checklist == null)
                {
                    return NotFound();
                }

                return View(nameof(Index), MapToIndexViewModel(checklist, viewModel));
            }

            var dto = new CreateChecklistItemDto
            {
                BucketListEntryId = viewModel.BucketListEntryId,
                Title = viewModel.Title
            };

            bool isAdded = await _checklistService.AddAsync(dto, userId);

            if (!isAdded)
            {
                return BadRequest();
            }

            return RedirectToAction(nameof(Index), new { bucketListEntryId = viewModel.BucketListEntryId });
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

            ChecklistItemForEditDto? itemDto = await _checklistService.GetForEditAsync(id, userId);

            if (itemDto == null)
            {
                return NotFound();
            }

            var viewModel = new EditChecklistItemViewModel
            {
                Id = itemDto.Id,
                BucketListEntryId = itemDto.BucketListEntryId,
                DestinationName = itemDto.DestinationName,
                Title = itemDto.Title,
                IsCompleted = itemDto.IsCompleted
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditChecklistItemViewModel viewModel)
        {
            if (viewModel.Id <= 0)
            {
                return BadRequest();
            }

            string? userId = GetCurrentUserId();

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            if (!string.IsNullOrWhiteSpace(viewModel.Title) &&
                viewModel.Title.Trim().Length < ChecklistItemTitleMinLength)
            {
                ModelState.AddModelError(nameof(viewModel.Title), ViewModelChecklistItemTitleWhitespaceErrorMessage);
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var dto = new UpdateChecklistItemDto
            {
                Id = viewModel.Id,
                Title = viewModel.Title,
                IsCompleted = viewModel.IsCompleted
            };

            int? bucketListEntryId = await _checklistService.UpdateAsync(dto, userId);

            if (bucketListEntryId == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index), new { bucketListEntryId = bucketListEntryId.Value });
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

            int? bucketListEntryId = await _checklistService.DeleteAsync(id, userId);

            if (bucketListEntryId == null)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index), new { bucketListEntryId = bucketListEntryId.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id, int? bucketListEntryId = null)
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

            bool? isCompleted = await _checklistService.ToggleCompletedAsync(id, userId);

            if (isCompleted == null)
            {
                return NotFound();
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { isCompleted = isCompleted.Value });
            }

            if (bucketListEntryId.HasValue && bucketListEntryId.Value > 0)
            {
                return RedirectToAction(nameof(Index), new { bucketListEntryId = bucketListEntryId.Value });
            }

            return RedirectToAction(nameof(BucketListController.Index), "BucketList");
        }

        private static ChecklistIndexViewModel MapToIndexViewModel(
            BucketListChecklistDto checklist,
            CreateChecklistItemViewModel? newItem = null)
        {
            return new ChecklistIndexViewModel
            {
                BucketListEntryId = checklist.BucketListEntryId,
                DestinationId = checklist.DestinationId,
                DestinationName = checklist.DestinationName,
                Country = checklist.Country,
                Items = checklist.Items.Select(i => new ChecklistItemViewModel
                {
                    Id = i.Id,
                    Title = i.Title,
                    IsCompleted = i.IsCompleted
                }),
                NewItem = newItem ?? new CreateChecklistItemViewModel
                {
                    BucketListEntryId = checklist.BucketListEntryId
                }
            };
        }
    }
}
