using BucketListTravel.Common;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository.Contracts;
using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.DTOs.Admin;
using BucketListTravel.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.Services
{
    public class AdminService : IAdminService
    {
        private readonly IDestinationRepository _destinationRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IBucketListRepository _bucketListRepository;
        private readonly UserManager<IdentityUser> _userManager;

        public AdminService(
            IDestinationRepository destinationRepository,
            ICategoryRepository categoryRepository,
            IReviewRepository reviewRepository,
            IBucketListRepository bucketListRepository,
            UserManager<IdentityUser> userManager)
        {
            _destinationRepository = destinationRepository;
            _categoryRepository = categoryRepository;
            _reviewRepository = reviewRepository;
            _bucketListRepository = bucketListRepository;
            _userManager = userManager;
        }

        public async Task<AdminDashboardStatsDto> GetDashboardStatsAsync()
        {
            int totalUsers = await _userManager.Users.CountAsync();
            int activeDestinations = await _destinationRepository.AllAsNoTracking().CountAsync();
            int allDestinations = await _destinationRepository.AllWithDeletedAsNoTracking().CountAsync();
            int totalCategories = await _categoryRepository.AllAsNoTracking().CountAsync();
            int totalBucketListSaves = await _bucketListRepository.AllAsNoTracking().CountAsync();
            int activeReviews = await _reviewRepository.AllWithDeletedAsNoTracking().CountAsync(r => !r.IsDeleted);
            int deletedReviews = await _reviewRepository.AllWithDeletedAsNoTracking().CountAsync(r => r.IsDeleted);

            IEnumerable<TopDestinationStatDto> topDestinations = await _destinationRepository
                .AllAsNoTracking()
                .OrderByDescending(d => d.BucketListEntries.Count())
                .ThenByDescending(d => d.Reviews.Select(r => (double?)r.Rating).Average() ?? 0.0)
                .ThenBy(d => d.Name)
                .Take(5)
                .Select(d => new TopDestinationStatDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    CategoryName = d.Category.Name,
                    BucketListCount = d.BucketListEntries.Count(),
                    AverageRating = d.Reviews.Select(r => (double?)r.Rating).Average() ?? 0.0
                })
                .ToArrayAsync();

            return new AdminDashboardStatsDto
            {
                TotalUsers = totalUsers,
                ActiveDestinations = activeDestinations,
                DeletedDestinations = allDestinations - activeDestinations,
                TotalCategories = totalCategories,
                TotalBucketListSaves = totalBucketListSaves,
                ActiveReviews = activeReviews,
                DeletedReviews = deletedReviews,
                TopSavedDestinations = topDestinations
            };
        }

        public async Task<IEnumerable<AdminDestinationItemDto>> GetAllDestinationsWithDeletedAsync()
        {
            return await _destinationRepository
                .AllWithDeletedAsNoTracking()
                .OrderBy(d => d.IsDeleted)
                .ThenBy(d => d.Name)
                .ThenBy(d => d.Country)
                .Select(d => new AdminDestinationItemDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Country = d.Country,
                    CategoryName = d.Category.Name,
                    OwnerName = d.Owner != null ? d.Owner.UserName : null,
                    IsDeleted = d.IsDeleted,
                    ReviewsCount = d.Reviews.Count(r => !r.IsDeleted),
                    BucketListCount = d.BucketListEntries.Count()
                })
                .ToArrayAsync();
        }

        public async Task<DestinationForEditDto?> GetDestinationForAdminEditAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return await _destinationRepository
                .AllWithDeletedAsNoTracking()
                .Where(d => d.Id == id)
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
        }

        public async Task<bool> UpdateDestinationAsAdminAsync(UpdateDestinationDto dto)
        {
            if (dto == null ||
                dto.Id <= 0 ||
                string.IsNullOrWhiteSpace(dto.Name) ||
                dto.Name.Trim().Length > DestinationNameMaxLength ||
                string.IsNullOrWhiteSpace(dto.Country) ||
                dto.Country.Trim().Length > DestinationCountryMaxLength ||
                (!string.IsNullOrWhiteSpace(dto.Description) && dto.Description.Trim().Length > DestinationDescriptionMaxLength) ||
                (!string.IsNullOrWhiteSpace(dto.ImageUrl) && dto.ImageUrl.Trim().Length > DestinationImageUrlMaxLength) ||
                dto.CategoryId <= 0)
            {
                return false;
            }

            Destination? destination = await _destinationRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(d => d.Id == dto.Id);

            if (destination == null)
            {
                return false;
            }

            destination.Name = dto.Name.Trim();
            destination.Country = dto.Country.Trim();
            destination.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            destination.ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? null : dto.ImageUrl.Trim();
            destination.CategoryId = dto.CategoryId;

            await _destinationRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SoftDeleteDestinationAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            Destination? destination = await _destinationRepository
                .All()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (destination == null)
            {
                return false;
            }

            _destinationRepository.SoftDelete(destination);
            await _destinationRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreDestinationAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            Destination? destination = await _destinationRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(d => d.Id == id && d.IsDeleted);

            if (destination == null)
            {
                return false;
            }

            string normalizedName = destination.Name.Trim().ToLower();
            string normalizedCountry = destination.Country.Trim().ToLower();

            bool hasActiveDuplicate = await _destinationRepository
                .AllAsNoTracking()
                .AnyAsync(d =>
                    d.Id != destination.Id &&
                    d.Name.ToLower() == normalizedName &&
                    d.Country.ToLower() == normalizedCountry);

            if (hasActiveDuplicate)
            {
                return false;
            }

            _destinationRepository.Recover(destination);
            await _destinationRepository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AdminCategoryItemDto>> GetAllCategoriesWithCountsAsync()
        {
            return await _categoryRepository
                .AllAsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new AdminCategoryItemDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ActiveDestinationsCount = _destinationRepository.AllWithDeletedAsNoTracking().Count(d => d.CategoryId == c.Id && !d.IsDeleted),
                    TotalDestinationsCount = _destinationRepository.AllWithDeletedAsNoTracking().Count(d => d.CategoryId == c.Id)
                })
                .ToArrayAsync();
        }

        public async Task<AdminCategoryItemDto?> GetCategoryByIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return await _categoryRepository
                .AllAsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new AdminCategoryItemDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ActiveDestinationsCount = _destinationRepository.AllWithDeletedAsNoTracking().Count(d => d.CategoryId == c.Id && !d.IsDeleted),
                    TotalDestinationsCount = _destinationRepository.AllWithDeletedAsNoTracking().Count(d => d.CategoryId == c.Id)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> CategoryNameExistsAsync(string name, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            string normalized = name.Trim().ToLower();

            return await _categoryRepository
                .AllAsNoTracking()
                .AnyAsync(c =>
                    c.Name.ToLower() == normalized &&
                    (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<bool> CreateCategoryAsync(string name)
        {
            if (!IsValidCategoryName(name) || await CategoryNameExistsAsync(name))
            {
                return false;
            }

            var category = new Category
            {
                Name = name.Trim()
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCategoryAsync(int id, string name)
        {
            if (id <= 0 || !IsValidCategoryName(name) || await CategoryNameExistsAsync(name, id))
            {
                return false;
            }

            Category? category = await _categoryRepository
                .All()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return false;
            }

            category.Name = name.Trim();
            await _categoryRepository.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string? ErrorMessage)> DeleteCategoryAsync(int id)
        {
            if (id <= 0)
            {
                return (false, null);
            }

            Category? category = await _categoryRepository
                .All()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return (false, null);
            }

            bool hasDestinations = await _destinationRepository
                .AllWithDeletedAsNoTracking()
                .AnyAsync(d => d.CategoryId == id);

            if (hasDestinations)
            {
                return (false, ViewModelCategoryHasDestinationsErrorMessage);
            }

            _categoryRepository.Remove(category);
            await _categoryRepository.SaveChangesAsync();
            return (true, null);
        }

        public async Task<IEnumerable<AdminReviewItemDto>> GetAllReviewsWithDeletedAsync()
        {
            return await _reviewRepository
                .AllWithDeletedAsNoTracking()
                .OrderBy(r => r.IsDeleted)
                .ThenByDescending(r => r.CreatedOn)
                .Select(r => new AdminReviewItemDto
                {
                    Id = r.Id,
                    DestinationId = r.DestinationId,
                    DestinationName = r.Destination.Name,
                    IsDestinationDeleted = r.Destination.IsDeleted,
                    AuthorName = r.Author.UserName ?? "Traveler",
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedOn = r.CreatedOn,
                    IsDeleted = r.IsDeleted
                })
                .ToArrayAsync();
        }

        public async Task<bool> SoftDeleteReviewAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            Review? review = await _reviewRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDeleted);

            if (review == null)
            {
                return false;
            }

            _reviewRepository.SoftDelete(review);
            await _reviewRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreReviewAsync(int id)
        {
            if (id <= 0)
            {
                return false;
            }

            Review? review = await _reviewRepository
                .AllWithDeleted()
                .FirstOrDefaultAsync(r => r.Id == id && r.IsDeleted);

            if (review == null)
            {
                return false;
            }

            bool hasActiveDuplicate = await _reviewRepository
                .AllWithDeletedAsNoTracking()
                .AnyAsync(r =>
                    r.Id != review.Id &&
                    !r.IsDeleted &&
                    r.AuthorId == review.AuthorId &&
                    r.DestinationId == review.DestinationId);

            if (hasActiveDuplicate)
            {
                return false;
            }

            _reviewRepository.Recover(review);
            await _reviewRepository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AdminUserItemDto>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.UserName)
                .ToListAsync();

            var adminUsers = await _userManager.GetUsersInRoleAsync(RoleConstants.AdministratorRoleName);
            var adminUserIds = adminUsers.Select(u => u.Id).ToHashSet();

            var destinationCounts = await _destinationRepository
                .AllAsNoTracking()
                .Where(d => d.OwnerId != null)
                .GroupBy(d => d.OwnerId!)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            var reviewCounts = await _reviewRepository
                .AllWithDeletedAsNoTracking()
                .GroupBy(r => r.AuthorId)
                .Select(g => new { UserId = g.Key, Count = g.Count(r => !r.IsDeleted) })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            var bucketListCounts = await _bucketListRepository
                .AllAsNoTracking()
                .GroupBy(b => b.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            return users.Select(u => new AdminUserItemDto
            {
                Id = u.Id,
                UserName = u.UserName ?? u.Email ?? "Unknown",
                Email = u.Email ?? string.Empty,
                IsAdministrator = adminUserIds.Contains(u.Id),
                CreatedDestinationsCount = destinationCounts.GetValueOrDefault(u.Id, 0),
                ReviewsCount = reviewCounts.GetValueOrDefault(u.Id, 0),
                BucketListCount = bucketListCounts.GetValueOrDefault(u.Id, 0)
            }).ToArray();
        }

        public async Task<(bool Success, string? ErrorMessage)> ToggleAdminRoleAsync(string targetUserId, string currentAdminUserId)
        {
            if (string.IsNullOrWhiteSpace(targetUserId))
            {
                return (false, "Invalid user specified.");
            }

            if (targetUserId == currentAdminUserId)
            {
                return (false, "You cannot remove the Administrator role from your own account.");
            }

            IdentityUser? user = await _userManager.FindByIdAsync(targetUserId);
            if (user == null)
            {
                return (false, null);
            }

            bool isAdmin = await _userManager.IsInRoleAsync(user, RoleConstants.AdministratorRoleName);

            IdentityResult result = isAdmin
                ? await _userManager.RemoveFromRoleAsync(user, RoleConstants.AdministratorRoleName)
                : await _userManager.AddToRoleAsync(user, RoleConstants.AdministratorRoleName);

            if (!result.Succeeded)
            {
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            if (!await _userManager.IsInRoleAsync(user, RoleConstants.UserRoleName))
            {
                await _userManager.AddToRoleAsync(user, RoleConstants.UserRoleName);
            }

            return (true, null);
        }

        private static bool IsValidCategoryName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            int trimmedLength = name.Trim().Length;
            return trimmedLength >= CategoryNameMinLength && trimmedLength <= CategoryNameMaxLength;
        }
    }
}

