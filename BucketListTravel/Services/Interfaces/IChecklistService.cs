using BucketListTravel.Services.DTOs;

namespace BucketListTravel.Services.Interfaces
{
    public interface IChecklistService
    {
        Task<BucketListChecklistDto?> GetChecklistAsync(int bucketListEntryId, string userId);

        Task<bool> AddAsync(CreateChecklistItemDto dto, string userId);

        Task<ChecklistItemForEditDto?> GetForEditAsync(int id, string userId);

        Task<int?> UpdateAsync(UpdateChecklistItemDto dto, string userId);

        Task<int?> DeleteAsync(int id, string userId);

        Task<bool?> ToggleCompletedAsync(int id, string userId);
    }
}
