using BucketListTravel.Data.Models;
using BucketListTravel.Repository.Contracts;
using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static BucketListTravel.Common.EntityValidation;

namespace BucketListTravel.Services
{
    public class ChecklistService : IChecklistService
    {
        private readonly IChecklistItemRepository _checklistRepository;
        private readonly IBucketListRepository _bucketListRepository;

        public ChecklistService(
            IChecklistItemRepository checklistRepository,
            IBucketListRepository bucketListRepository)
        {
            _checklistRepository = checklistRepository;
            _bucketListRepository = bucketListRepository;
        }

        public async Task<BucketListChecklistDto?> GetChecklistAsync(int bucketListEntryId, string userId)
        {
            if (bucketListEntryId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            BucketListChecklistDto? checklist = await _bucketListRepository
                .AllAsNoTracking()
                .Where(e => e.Id == bucketListEntryId
                            && e.UserId == userId)
                .Select(c => new BucketListChecklistDto
                {
                    BucketListEntryId = c.Id,
                    DestinationId = c.DestinationId,
                    DestinationName = c.Destination.Name,
                    Country = c.Destination.Country,
                    Items = c.ChecklistItems
                        .OrderBy(i => i.IsCompleted)
                        .ThenBy(i => i.Id)
                        .Select(i => new ChecklistItemDto
                        {
                            Id = i.Id,
                            Title = i.Title,
                            IsCompleted = i.IsCompleted
                        })
                        .ToArray()
                })
                .FirstOrDefaultAsync();

            return checklist;
        }

        public async Task<bool> AddAsync(CreateChecklistItemDto dto, string userId)
        {
            if (dto == null || dto.BucketListEntryId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return false;
            }

            if (!IsValidTitle(dto.Title))
            {
                return false;
            }

            bool entryBelongsToUser = await _bucketListRepository
                .AllAsNoTracking()
                .AnyAsync(e => e.Id == dto.BucketListEntryId && e.UserId == userId);

            if (!entryBelongsToUser)
            {
                return false;
            }

            var item = new ChecklistItem
            {
                BucketListEntryId = dto.BucketListEntryId,
                Title = dto.Title.Trim(),
                IsCompleted = false
            };

            await _checklistRepository.AddAsync(item);
            await _checklistRepository.SaveChangesAsync();

            return true;
        }

        public async Task<ChecklistItemForEditDto?> GetForEditAsync(int id, string userId)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            return await _checklistRepository
                .AllAsNoTracking()
                .Where(i => i.Id == id && i.BucketListEntry.UserId == userId)
                .Select(i => new ChecklistItemForEditDto
                {
                    Id = i.Id,
                    BucketListEntryId = i.BucketListEntryId,
                    DestinationName = i.BucketListEntry.Destination.Name,
                    Title = i.Title,
                    IsCompleted = i.IsCompleted
                })
                .FirstOrDefaultAsync();
        }

        public async Task<int?> UpdateAsync(UpdateChecklistItemDto dto, string userId)
        {
            if (dto == null || dto.Id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            if (!IsValidTitle(dto.Title))
            {
                return null;
            }

            ChecklistItem? item = await _checklistRepository
                .All()
                .FirstOrDefaultAsync(i => i.Id == dto.Id && i.BucketListEntry.UserId == userId);

            if (item == null)
            {
                return null;
            }

            item.Title = dto.Title.Trim();
            item.IsCompleted = dto.IsCompleted;

            await _checklistRepository.SaveChangesAsync();

            return item.BucketListEntryId;
        }

        public async Task<int?> DeleteAsync(int id, string userId)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            ChecklistItem? item = await _checklistRepository
                .All()
                .FirstOrDefaultAsync(i => i.Id == id && i.BucketListEntry.UserId == userId);

            if (item == null)
            {
                return null;
            }

            int bucketListEntryId = item.BucketListEntryId;

            _checklistRepository.Remove(item);
            await _checklistRepository.SaveChangesAsync();

            return bucketListEntryId;
        }

        public async Task<bool?> ToggleCompletedAsync(int id, string userId)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            ChecklistItem? item = await _checklistRepository
                .All()
                .FirstOrDefaultAsync(i => i.Id == id && i.BucketListEntry.UserId == userId);

            if (item == null)
            {
                return null;
            }

            item.IsCompleted = !item.IsCompleted;
            await _checklistRepository.SaveChangesAsync();

            return item.IsCompleted;
        }

        private static bool IsValidTitle(string? title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return false;
            }

            int trimmedLength = title.Trim().Length;
            return trimmedLength >= ChecklistItemTitleMinLength && trimmedLength <= ChecklistItemTitleMaxLength;
        }
    }
}
