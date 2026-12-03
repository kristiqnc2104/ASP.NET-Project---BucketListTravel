using BucketListTravel.Services.DTOs;

namespace BucketListTravel.Services.Interfaces
{
    public interface IReviewService
    {
        Task<string?> GetDestinationNameForCreateAsync(int destinationId, string userId);

        Task<bool> HasUserReviewedAsync(int destinationId, string userId);

        Task<bool> CreateAsync(CreateReviewDto dto, string userId);

        Task<ReviewForEditDto?> GetForEditAsync(int id, string userId);

        Task<int?> UpdateAsync(UpdateReviewDto dto, string userId);

        Task<int?> DeleteAsync(int id, string userId, bool isAdmin = false);
    }
}
