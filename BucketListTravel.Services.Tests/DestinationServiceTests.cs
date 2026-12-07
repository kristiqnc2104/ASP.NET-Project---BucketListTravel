using BucketListTravel.Common.Enums;
using BucketListTravel.Data;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository;
using BucketListTravel.Services.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BucketListTravel.Services.Tests
{
    [TestFixture]
    public class DestinationServiceTests
    {
        private BucketListTravelDbContext _dbContext = null!;
        private DestinationService _service = null!;

        [SetUp]
        public async Task SetUp()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<BucketListTravelDbContext>()
                .UseInMemoryDatabase($"DestinationsTestDb_{Guid.NewGuid():N}")
                .Options;

            _dbContext = new BucketListTravelDbContext(options);

            _dbContext.Users.AddRange(
                new IdentityUser { Id = "user-1", UserName = "alice", Email = "alice@test.com" },
                new IdentityUser { Id = "user-2", UserName = "bob", Email = "bob@test.com" });

            _dbContext.Categories.AddRange(
                new Category { Id = 1, Name = "Beach" },
                new Category { Id = 2, Name = "Mountain" });

            _dbContext.Destinations.AddRange(
                new Destination
                {
                    Id = 1,
                    Name = "Santorini",
                    Country = "Greece",
                    Description = "Volcanic island sunsets",
                    ImageUrl = "https://example.com/santorini.jpg",
                    CategoryId = 1,
                    OwnerId = "user-1",
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 2,
                    Name = "Swiss Alps",
                    Country = "Switzerland",
                    Description = "Snowy peaks and hiking trails",
                    ImageUrl = "https://example.com/alps.jpg",
                    CategoryId = 2,
                    OwnerId = "user-2",
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 3,
                    Name = "Hidden Cove",
                    Country = "Greece",
                    CategoryId = 1,
                    OwnerId = "user-1",
                    IsDeleted = true
                });

            _dbContext.Reviews.AddRange(
                new Review
                {
                    Id = 1,
                    DestinationId = 2,
                    AuthorId = "user-1",
                    Rating = 5,
                    Comment = "Breathtaking alpine scenery!",
                    CreatedOn = DateTime.UtcNow.AddDays(-1)
                },
                new Review
                {
                    Id = 2,
                    DestinationId = 1,
                    AuthorId = "user-2",
                    Rating = 5,
                    Comment = "Unforgettable sunset!",
                    CreatedOn = DateTime.UtcNow
                });

            _dbContext.BucketListEntries.Add(new BucketListEntry
            {
                Id = 1,
                DestinationId = 1,
                UserId = "user-1",
                Status = VisitStatus.WantToVisit,
                DateAdded = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();

            _service = new DestinationService(
                new DestinationRepository(_dbContext),
                new CategoryRepository(_dbContext),
                new BucketListRepository(_dbContext));
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task CreateDestinationAsync_ValidInput_PersistsTrimmedDestination()
        {
            // Arrange
            var dto = new CreateDestinationDto
            {
                Name = "  Kyoto  ",
                Country = "  Japan  ",
                Description = "  Historic temples  ",
                ImageUrl = "   ",
                CategoryId = 1
            };

            // Act
            await _service.CreateDestinationAsync(dto, "user-1");

            // Assert
            Destination? created = await _dbContext.Destinations
                .FirstOrDefaultAsync(d => d.Name == "Kyoto");

            Assert.That(created, Is.Not.Null);
            Assert.That(created!.Country, Is.EqualTo("Japan"));
            Assert.That(created.ImageUrl, Is.Null);
        }

        [Test]
        public void CreateDestinationAsync_InvalidName_ThrowsArgumentException()
        {
            // Arrange
            var dto = new CreateDestinationDto
            {
                Name = "   ",
                Country = "Italy",
                CategoryId = 1
            };

            // Act & Assert
            Assert.ThrowsAsync<ArgumentException>(() => _service.CreateDestinationAsync(dto, "user-1"));
        }

        [Test]
        public async Task DeleteRangeAsync_MixedOwnedAndForeignIds_SoftDeletesOnlyOwnedDestinations()
        {
            // Arrange
            int[] selectedIds = { 1, 2 };

            // Act
            await _service.DeleteRangeAsync(selectedIds, "user-1");

            // Assert
            Destination dest1 = await _dbContext.Destinations.IgnoreQueryFilters().FirstAsync(d => d.Id == 1);
            Destination dest2 = await _dbContext.Destinations.IgnoreQueryFilters().FirstAsync(d => d.Id == 2);

            Assert.That(dest1.IsDeleted, Is.True);
            Assert.That(dest2.IsDeleted, Is.False);
        }

        [Test]
        public async Task GetAllCategoriesAsync_ExistingCategories_ReturnsOrderedByName()
        {
            // Arrange & Act
            Category[] categories = (await _service.GetAllCategoriesAsync()).ToArray();

            // Assert
            Assert.That(categories.Select(c => c.Name), Is.EqualTo(new[] { "Beach", "Mountain" }));
        }

        [Test]
        public async Task GetAllCountriesAsync_ActiveDestinations_ReturnsDistinctSortedCountries()
        {
            // Arrange & Act
            string[] countries = (await _service.GetAllCountriesAsync()).ToArray();

            // Assert
            Assert.That(countries, Is.EqualTo(new[] { "Greece", "Switzerland" }));
        }

        [Test]
        public async Task CategoryExistsAsync_ExistingId_ReturnsTrue()
        {
            // Arrange
            int categoryId = 1;

            // Act
            bool exists = await _service.CategoryExistsAsync(categoryId);

            // Assert
            Assert.That(exists, Is.True);
        }

        [Test]
        public async Task DestinationExistsAsync_MatchingNameAndCountryIgnoringCase_ReturnsTrue()
        {
            // Arrange
            string name = "  santorini ";
            string country = " GREECE ";

            // Act
            bool exists = await _service.DestinationExistsAsync(name, country);

            // Assert
            Assert.That(exists, Is.True);
        }

        [Test]
        public async Task GetAllDestinationsAsync_WithSearchCategoryAndCountryFilters_ReturnsMatchingPage()
        {
            // Arrange
            var filter = new DestinationFilterDto
            {
                SearchTerm = "volcanic",
                CategoryId = 1,
                Country = "greece",
                SortBy = DestinationSorting.RatingDescending,
                PageNumber = 1,
                PageSize = 6
            };

            // Act
            PagedResultDto<GetAllDestinationsDto> result =
                await _service.GetAllDestinationsAsync("user-1", filter);

            // Assert
            Assert.That(result.TotalCount, Is.EqualTo(1));
            Assert.That(result.Items.Single().Name, Is.EqualTo("Santorini"));
            Assert.That(result.Items.Single().IsInBucketList, Is.True);
        }

        [Test]
        public async Task GetAllDestinationsAsync_NameDescendingSort_OrdersDescending()
        {
            // Arrange
            var filter = new DestinationFilterDto
            {
                SortBy = DestinationSorting.NameDescending,
                PageNumber = 1,
                PageSize = 6
            };

            // Act
            PagedResultDto<GetAllDestinationsDto> result =
                await _service.GetAllDestinationsAsync(null, filter);

            // Assert
            Assert.That(result.Items.First().Name, Is.EqualTo("Swiss Alps"));
        }

        [Test]
        public async Task GetSearchSuggestionsAsync_MatchingTerm_PrioritizesPrefixMatches()
        {
            // Arrange
            _dbContext.Destinations.Add(new Destination
            {
                Id = 10,
                Name = "New Swiss Valley",
                Country = "Austria",
                CategoryId = 2
            });
            await _dbContext.SaveChangesAsync();

            // Act
            DestinationSuggestionDto[] suggestions =
                (await _service.GetSearchSuggestionsAsync("swiss", 5)).ToArray();

            // Assert
            Assert.That(suggestions, Has.Length.EqualTo(2));
            Assert.That(suggestions[0].Name, Is.EqualTo("Swiss Alps"));
        }

        [Test]
        public async Task GetMyDestinationsAsync_ValidOwner_ReturnsOnlyActiveOwnedDestinations()
        {
            // Arrange
            string userId = "user-1";

            // Act
            GetAllDestinationsDto[] myItems = (await _service.GetMyDestinationsAsync(userId)).ToArray();

            // Assert
            Assert.That(myItems, Has.Length.EqualTo(1));
            Assert.That(myItems[0].Name, Is.EqualTo("Santorini"));
        }

        [Test]
        public async Task GetDestinationByIdAsync_NonOwner_ReturnsNull()
        {
            // Arrange
            int destinationId = 2;
            string userId = "user-1";

            // Act
            DestinationForEditDto? result = await _service.GetDestinationByIdAsync(destinationId, userId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetDestinationDetailsAsync_ExistingActiveDestination_ReturnsDetailsWithReviews()
        {
            // Arrange
            int destinationId = 2;
            string userId = "user-1";

            // Act
            DestinationDetailsDto? details = await _service.GetDestinationDetailsAsync(destinationId, userId);

            // Assert
            Assert.That(details, Is.Not.Null);
            Assert.That(details!.AverageRating, Is.EqualTo(5.0));
            Assert.That(details.HasUserReviewed, Is.True);
        }

        [Test]
        public async Task UpdateDestinationAsync_ValidInputByOwner_UpdatesEntityAndReturnsTrue()
        {
            // Arrange
            var updateDto = new UpdateDestinationDto
            {
                Id = 1,
                Name = "Santorini Caldera",
                Country = "Greece",
                Description = "Updated description",
                CategoryId = 2
            };

            // Act
            bool updated = await _service.UpdateDestinationAsync(updateDto, "user-1");

            // Assert
            Assert.That(updated, Is.True);
            Destination refreshed = await _dbContext.Destinations.FirstAsync(d => d.Id == 1);
            Assert.That(refreshed.Name, Is.EqualTo("Santorini Caldera"));
        }

        [Test]
        public async Task UpdateDestinationAsync_UserIsNotOwner_ReturnsFalse()
        {
            // Arrange
            var updateDto = new UpdateDestinationDto
            {
                Id = 1,
                Name = "Santorini",
                Country = "Greece",
                CategoryId = 1
            };

            // Act
            bool updated = await _service.UpdateDestinationAsync(updateDto, "user-2");

            // Assert
            Assert.That(updated, Is.False);
        }
    }
}
