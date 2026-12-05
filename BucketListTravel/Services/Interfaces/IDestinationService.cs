using BucketListTravel.Data.Models;
using BucketListTravel.Services.DTOs;
namespace BucketListTravel.Services.Interfaces
{
    public interface IDestinationService
    {
        Task CreateDestinationAsync(CreateDestinationDto model, string userId);

        Task DeleteRangeAsync(IEnumerable<int> selectedIds, string userId);

        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        Task<IEnumerable<string>> GetAllCountriesAsync();

        Task<bool> CategoryExistsAsync(int categoryId);

        Task<bool> DestinationExistsAsync(string name, string country, int? excludeId = null);

        Task<PagedResultDto<GetAllDestinationsDto>> GetAllDestinationsAsync(string? userId, DestinationFilterDto filter);

        Task<IEnumerable<DestinationSuggestionDto>> GetSearchSuggestionsAsync(string? term, int maxResults);

        Task<IEnumerable<GetAllDestinationsDto>> GetMyDestinationsAsync(string userId);

        Task<DestinationForEditDto?> GetDestinationByIdAsync(int id, string userId);

        Task<DestinationDetailsDto?> GetDestinationDetailsAsync(int id, string? userId);

        Task<bool> UpdateDestinationAsync(UpdateDestinationDto model, string userId);
    }
}
