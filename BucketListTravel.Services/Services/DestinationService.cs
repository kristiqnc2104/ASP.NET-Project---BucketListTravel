
using BucketListTravel.Common.Enums;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository.Contracts;
using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static BucketListTravel.Common.EntityValidation;

namespace BucketListTravel.Services
{
    public class DestinationService : IDestinationService
    {
        private readonly IDestinationRepository _destinationRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBucketListRepository _bucketListRepository;

        public DestinationService(
            IDestinationRepository destinationRepository,
            ICategoryRepository categoryRepository,
            IBucketListRepository bucketListRepository)
        {
            _destinationRepository = destinationRepository;
            _categoryRepository = categoryRepository;
            _bucketListRepository = bucketListRepository;
        }

        public async Task CreateDestinationAsync(CreateDestinationDto model, string userId)
        {
            if (model == null ||
                string.IsNullOrWhiteSpace(userId) ||
                !IsValidDestinationInput(model.Name, model.Country, model.Description, model.ImageUrl, model.CategoryId))
            {
                throw new ArgumentException("Invalid destination input data.");
            }

            Destination destination = new Destination
            {
                Name = model.Name.Trim(),
                Country = model.Country.Trim(),
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim(),
                CategoryId = model.CategoryId,
                OwnerId = userId
            };

            await _destinationRepository.AddAsync(destination);
            await _destinationRepository.SaveChangesAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<int> selectedIds, string userId)
        {
            if (selectedIds == null || string.IsNullOrWhiteSpace(userId))
            {
                return;
            }

            int[] validIds = selectedIds.Where(id => id > 0).Distinct().ToArray();
            if (validIds.Length == 0)
            {
                return;
            }

            var destinations = await _destinationRepository.All()
                .Where(d => validIds.Contains(d.Id) && d.OwnerId == userId)
                .ToArrayAsync();

            if (destinations.Length == 0)
            {
                return;
            }

            _destinationRepository.RemoveRange(destinations);
            await _destinationRepository.SaveChangesAsync();
        }

        public async Task<IEnumerable<CategoryOptionDto>> GetAllCategoriesAsync()
        {
            return await _categoryRepository
                .AllAsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryOptionDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToArrayAsync();
        }

        public async Task<IEnumerable<string>> GetAllCountriesAsync()
        {
            return await _destinationRepository
                .AllAsNoTracking()
                .Select(d => d.Country)
                .Distinct()
                .OrderBy(c => c)
                .ToArrayAsync();
        }

        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await _categoryRepository
                .AllAsNoTracking()
                .AnyAsync(c => c.Id == categoryId);
        }

        public async Task<bool> DestinationExistsAsync(string name, string country, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(country))
            {
                return false;
            }

            string normalizedName = name.Trim().ToLower();
            string normalizedCountry = country.Trim().ToLower();

            return await _destinationRepository
                .AllAsNoTracking()
                .AnyAsync(d =>
                    d.Name.ToLower() == normalizedName &&
                    d.Country.ToLower() == normalizedCountry &&
                    (!excludeId.HasValue || d.Id != excludeId.Value));
        }

        public async Task<PagedResultDto<GetAllDestinationsDto>> GetAllDestinationsAsync(string? userId, DestinationFilterDto filter)
        {
            filter ??= new DestinationFilterDto();
            int pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
            int pageSize = filter.PageSize < 1 ? 1 : filter.PageSize;

            IQueryable<Destination> destinationsQuery = _destinationRepository.AllAsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                string normalizedSearch = filter.SearchTerm.Trim().ToLower();

                destinationsQuery = destinationsQuery.Where(d =>
                    d.Name.ToLower().Contains(normalizedSearch) ||
                    d.Country.ToLower().Contains(normalizedSearch) ||
                    (d.Description != null && d.Description.ToLower().Contains(normalizedSearch)));
            }

            if (filter.CategoryId.HasValue && filter.CategoryId.Value > 0)
            {
                destinationsQuery = destinationsQuery.Where(d => d.CategoryId == filter.CategoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Country))
            {
                string normalizedCountry = filter.Country.Trim().ToLower();
                destinationsQuery = destinationsQuery.Where(d => d.Country.ToLower() == normalizedCountry);
            }

            int totalCount = await destinationsQuery.CountAsync();

            destinationsQuery = filter.SortBy switch
            {
                DestinationSorting.NameDescending => destinationsQuery
                    .OrderByDescending(d => d.Name)
                    .ThenBy(d => d.Country)
                    .ThenBy(d => d.Id),
                DestinationSorting.CountryAscending => destinationsQuery
                    .OrderBy(d => d.Country)
                    .ThenBy(d => d.Name)
                    .ThenBy(d => d.Id),
                DestinationSorting.RatingDescending => destinationsQuery
                    .OrderByDescending(d => d.Reviews.Select(r => (double?)r.Rating).Average() ?? 0.0)
                    .ThenByDescending(d => d.Reviews.Count())
                    .ThenBy(d => d.Name)
                    .ThenBy(d => d.Id),
                DestinationSorting.MostReviewed => destinationsQuery
                    .OrderByDescending(d => d.Reviews.Count())
                    .ThenByDescending(d => d.Reviews.Select(r => (double?)r.Rating).Average() ?? 0.0)
                    .ThenBy(d => d.Name)
                    .ThenBy(d => d.Id),
                _ => destinationsQuery
                    .OrderBy(d => d.Name)
                    .ThenBy(d => d.Country)
                    .ThenBy(d => d.Id)
            };

            IEnumerable<GetAllDestinationsDto> allDestinationsDtos = await destinationsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(d => new GetAllDestinationsDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    ImageUrl = d.ImageUrl,
                    CategoryName = d.Category.Name,
                    IsInBucketList = userId != null && _bucketListRepository.AllAsNoTracking().Any(ble => ble.DestinationId == d.Id && ble.UserId == userId),
                    AverageRating = d.Reviews.Select(r => (double?)r.Rating).Average() ?? 0.0,
                    ReviewsCount = d.Reviews.Count()
                })
                .ToArrayAsync();

            return new PagedResultDto<GetAllDestinationsDto>
            {
                Items = allDestinationsDtos,
                TotalCount = totalCount
            };
        }

        public async Task<IEnumerable<DestinationSuggestionDto>> GetSearchSuggestionsAsync(string? term, int maxResults)
        {
            if (string.IsNullOrWhiteSpace(term) || maxResults <= 0)
            {
                return Array.Empty<DestinationSuggestionDto>();
            }

            string normalizedTerm = term.Trim().ToLower();

            DestinationSuggestionDto[] suggestions = await _destinationRepository
                .AllAsNoTracking()
                .Where(d =>
                    d.Name.ToLower().Contains(normalizedTerm) ||
                    d.Country.ToLower().Contains(normalizedTerm))
                .OrderByDescending(d => d.Name.ToLower().StartsWith(normalizedTerm))
                .ThenBy(d => d.Name)
                .ThenBy(d => d.Country)
                .Take(maxResults)
                .Select(d => new DestinationSuggestionDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    CategoryName = d.Category.Name,
                    AverageRating = Math.Round(d.Reviews.Select(r => (double?)r.Rating).Average() ?? 0.0, 1)
                })
                .ToArrayAsync();

            return suggestions;
        }

        public async Task<IEnumerable<GetAllDestinationsDto>> GetMyDestinationsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Array.Empty<GetAllDestinationsDto>();
            }

            return await _destinationRepository.AllAsNoTracking()
                .Where(d => d.OwnerId == userId)
                .OrderBy(d => d.Name)
                .ThenBy(d => d.Country)
                .Select(d => new GetAllDestinationsDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    ImageUrl = d.ImageUrl,
                    CategoryName = d.Category.Name,

                    IsInBucketList = _bucketListRepository
                        .AllAsNoTracking()
                        .Any(ble => 
                            ble.DestinationId == d.Id && 
                            ble.UserId == userId)
                })
                .ToArrayAsync();
        }

        public async Task<DestinationForEditDto?> GetDestinationByIdAsync(int id, string userId)
        {
            if (id <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return null;
            }

            DestinationForEditDto? destinationForEdit = await _destinationRepository.AllAsNoTracking()
                .Where(d => d.Id == id && d.OwnerId == userId)
                .Select(d => new DestinationForEditDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    Description = d.Description,
                    ImageUrl = d.ImageUrl,
                    CategoryId = d.CategoryId

                })
                .FirstOrDefaultAsync();

            return destinationForEdit;
        }

        public async Task<DestinationDetailsDto?> GetDestinationDetailsAsync(int id, string? userId)
        {
            if (id <= 0)
            {
                return null;
            }

            DestinationDetailsDto? destinationDetails = await _destinationRepository.AllAsNoTracking()
                .Where(d => d.Id == id)
                .Select(d => new DestinationDetailsDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    Description = d.Description,
                    ImageUrl = d.ImageUrl,
                    CategoryName = d.Category.Name,
                    IsInBucketList = userId != null && _bucketListRepository
                        .AllAsNoTracking()
                        .Any(ble => 
                            ble.DestinationId == d.Id && 
                            ble.UserId == userId),
                    AverageRating = d.Reviews
                        .Select(r => (double?)r.Rating)
                        .Average() ?? 0.0,
                    ReviewsCount = d.Reviews.Count(),
                    HasUserReviewed = userId != null && d.Reviews.Any(r => r.AuthorId == userId),
                    Reviews = d.Reviews
                        .OrderByDescending(r => r.CreatedOn)
                        .ThenByDescending(r => r.Id)
                        .Select(r => new ReviewItemDto
                        {
                            Id = r.Id,
                            AuthorId = r.AuthorId,
                            AuthorName = r.Author.UserName ?? "Traveler",
                            Rating = r.Rating,
                            Comment = r.Comment,
                            CreatedOn = r.CreatedOn
                        })
                        .ToArray()
                })
                .FirstOrDefaultAsync();

            return destinationDetails;
        }

        public async Task<bool> UpdateDestinationAsync(UpdateDestinationDto model, string userId)
        {
            if (model == null ||
                model.Id <= 0 ||
                string.IsNullOrWhiteSpace(userId) ||
                !IsValidDestinationInput(model.Name, model.Country, model.Description, model.ImageUrl, model.CategoryId))
            {
                return false;
            }

            var destination = await _destinationRepository.All()
                .FirstOrDefaultAsync(d => d.Id == model.Id && d.OwnerId == userId);

            if (destination == null)
            {
                return false;
            }

            destination.Name = model.Name.Trim();
            destination.Country = model.Country.Trim();
            destination.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
            destination.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();
            destination.CategoryId = model.CategoryId;

            await _destinationRepository.SaveChangesAsync();

            return true;
        }

        private static bool IsValidDestinationInput(
            string? name,
            string? country,
            string? description,
            string? imageUrl,
            int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > DestinationNameMaxLength)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(country) || country.Trim().Length > DestinationCountryMaxLength)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(description) && description.Trim().Length > DestinationDescriptionMaxLength)
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(imageUrl) && imageUrl.Trim().Length > DestinationImageUrlMaxLength)
            {
                return false;
            }

            return categoryId > 0;
        }
    }
}
