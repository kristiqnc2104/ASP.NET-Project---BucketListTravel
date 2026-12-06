using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.DTOs.Admin;

namespace BucketListTravel.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardStatsDto> GetDashboardStatsAsync();

        Task<IEnumerable<AdminDestinationItemDto>> GetAllDestinationsWithDeletedAsync();

        Task<DestinationForEditDto?> GetDestinationForAdminEditAsync(int id);

        Task<bool> UpdateDestinationAsAdminAsync(UpdateDestinationDto dto);

        Task<bool> SoftDeleteDestinationAsync(int id);

        Task<bool> RestoreDestinationAsync(int id);

        Task<IEnumerable<AdminCategoryItemDto>> GetAllCategoriesWithCountsAsync();

        Task<AdminCategoryItemDto?> GetCategoryByIdAsync(int id);

        Task<bool> CategoryNameExistsAsync(string name, int? excludeId = null);

        Task<bool> CreateCategoryAsync(string name);

        Task<bool> UpdateCategoryAsync(int id, string name);

        Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id);

        Task<IEnumerable<AdminReviewItemDto>> GetAllReviewsWithDeletedAsync();

        Task<bool> SoftDeleteReviewAsync(int id);

        Task<bool> RestoreReviewAsync(int id);

        Task<IEnumerable<AdminUserItemDto>> GetAllUsersAsync();

        Task<(bool Success, string? ErrorMessage)> ToggleAdminRoleAsync(string targetUserId, string currentAdminUserId);
    }
}

