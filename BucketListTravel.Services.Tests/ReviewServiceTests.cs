using BucketListTravel.Data;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository;
using BucketListTravel.Services.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BucketListTravel.Services.Tests
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private BucketListTravelDbContext _dbContext = null!;
        private ReviewService _service = null!;

        [SetUp]
        public async Task SetUp()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<BucketListTravelDbContext>()
                .UseInMemoryDatabase($"ReviewsTestDb_{Guid.NewGuid():N}")
                .Options;

            _dbContext = new BucketListTravelDbContext(options);

            _dbContext.Users.AddRange(
                new IdentityUser { Id = "user-1", UserName = "alice" },
                new IdentityUser { Id = "user-2", UserName = "bob" },
                new IdentityUser { Id = "admin-1", UserName = "admin" });

            _dbContext.Categories.Add(new Category { Id = 1, Name = "History" });

            _dbContext.Destinations.AddRange(
                new Destination { Id = 1, Name = "Rome", Country = "Italy", CategoryId = 1 },
                new Destination { Id = 2, Name = "Athens", Country = "Greece", CategoryId = 1 });

            _dbContext.Reviews.Add(new Review
            {
                Id = 1,
                DestinationId = 1,
                AuthorId = "user-1",
                Rating = 5,
                Comment = "Incredible ancient monuments!",
                CreatedOn = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();

            _service = new ReviewService(
                new ReviewRepository(_dbContext),
                new DestinationRepository(_dbContext));
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task HasUserReviewedAsync_ExistingAuthorReview_ReturnsTrue()
        {
            // Arrange
            int destinationId = 1;
            string userId = "user-1";

            // Act
            bool hasReviewed = await _service.HasUserReviewedAsync(destinationId, userId);

            // Assert
            Assert.That(hasReviewed, Is.True);
        }

        [Test]
        public async Task GetDestinationNameForCreateAsync_UnreviewedDestination_ReturnsDestinationName()
        {
            // Arrange
            int destinationId = 2;
            string userId = "user-1";

            // Act
            string? destinationName = await _service.GetDestinationNameForCreateAsync(destinationId, userId);

            // Assert
            Assert.That(destinationName, Is.EqualTo("Athens"));
        }

        [Test]
        public async Task GetDestinationNameForCreateAsync_AlreadyReviewed_ReturnsNull()
        {
            // Arrange
            int destinationId = 1;
            string userId = "user-1";

            // Act
            string? destinationName = await _service.GetDestinationNameForCreateAsync(destinationId, userId);

            // Assert
            Assert.That(destinationName, Is.Null);
        }

        [Test]
        public async Task CreateAsync_ValidInput_PersistsTrimmedReviewAndReturnsTrue()
        {
            // Arrange
            var dto = new CreateReviewDto
            {
                DestinationId = 2,
                Rating = 4,
                Comment = "  Wonderful historic walk!  "
            };

            // Act
            bool created = await _service.CreateAsync(dto, "user-1");

            // Assert
            Assert.That(created, Is.True);
            Review? saved = await _dbContext.Reviews
                .FirstOrDefaultAsync(r => r.DestinationId == 2 && r.AuthorId == "user-1");
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.Comment, Is.EqualTo("Wonderful historic walk!"));
        }

        [Test]
        public async Task CreateAsync_InvalidRating_ReturnsFalse()
        {
            // Arrange
            var dto = new CreateReviewDto
            {
                DestinationId = 2,
                Rating = 6,
                Comment = "Valid comment length"
            };

            // Act
            bool created = await _service.CreateAsync(dto, "user-2");

            // Assert
            Assert.That(created, Is.False);
        }

        [Test]
        public async Task GetForEditAsync_UserIsAuthor_ReturnsEditDto()
        {
            // Arrange
            int reviewId = 1;
            string userId = "user-1";

            // Act
            ReviewForEditDto? editDto = await _service.GetForEditAsync(reviewId, userId);

            // Assert
            Assert.That(editDto, Is.Not.Null);
            Assert.That(editDto!.DestinationName, Is.EqualTo("Rome"));
        }

        [Test]
        public async Task UpdateAsync_ValidInputByAuthor_UpdatesReviewAndReturnsDestinationId()
        {
            // Arrange
            var dto = new UpdateReviewDto
            {
                Id = 1,
                Rating = 4,
                Comment = "  Updated review text  "
            };

            // Act
            int? destinationId = await _service.UpdateAsync(dto, "user-1");

            // Assert
            Assert.That(destinationId, Is.EqualTo(1));
            Review updated = await _dbContext.Reviews.FirstAsync(r => r.Id == 1);
            Assert.That(updated.Comment, Is.EqualTo("Updated review text"));
        }

        [Test]
        public async Task DeleteAsync_AdminDeletesUserReview_SoftDeletesAndReturnsDestinationId()
        {
            // Arrange
            int reviewId = 1;
            string adminUserId = "admin-1";

            // Act
            int? deletedDestId = await _service.DeleteAsync(reviewId, adminUserId, isAdmin: true);

            // Assert
            Assert.That(deletedDestId, Is.EqualTo(1));
            Review softDeleted = await _dbContext.Reviews.IgnoreQueryFilters().FirstAsync(r => r.Id == 1);
            Assert.That(softDeleted.IsDeleted, Is.True);
        }

        [Test]
        public async Task DeleteAsync_NonAuthorNonAdmin_ReturnsNull()
        {
            // Arrange
            int reviewId = 1;
            string otherUserId = "user-2";

            // Act
            int? result = await _service.DeleteAsync(reviewId, otherUserId, isAdmin: false);

            // Assert
            Assert.That(result, Is.Null);
        }
    }
}
