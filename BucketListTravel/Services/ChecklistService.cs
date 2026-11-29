using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;

namespace BucketListTravel.Services
{
    public class ChecklistService : IChecklistService
    {
        public Task<BucketListChecklistDto?> GetChecklistAsync(int bucketListEntryId, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> AddAsync(CreateChecklistItemDto dto, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<ChecklistItemForEditDto?> GetForEditAsync(int id, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<int?> UpdateAsync(UpdateChecklistItemDto dto, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<int?> DeleteAsync(int id, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<bool?> ToggleCompletedAsync(int id, string userId)
        {
            throw new NotImplementedException();
        }
    }
}
