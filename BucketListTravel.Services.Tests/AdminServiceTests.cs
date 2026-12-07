using BucketListTravel.Common;
using BucketListTravel.Common.Enums;
using BucketListTravel.Data;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository;
using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.DTOs.Admin;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BucketListTravel.Services.Tests
{
    [TestFixture]
    public class AdminServiceTests
    {
        private BucketListTravelDbContext _dbContext = null!;
        private Mock<UserManager<IdentityUser>> _userManagerMock = null!;
        private AdminService _service = null!;
        private IdentityUser _adminUser = null!;
        private IdentityUser _regularUser = null!;

        [SetUp]
        public async Task SetUp()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<BucketListTravelDbContext>()
                .UseInMemoryDatabase($"AdminServiceTestDb_{Guid.NewGuid():N}")
                .Options;

            _dbContext = new BucketListTravelDbContext(options);

            _adminUser = new IdentityUser { Id = "admin-1", UserName = "admin", Email = "admin@test.com" };
            _regularUser = new IdentityUser { Id = "user-1", UserName = "traveler", Email = "traveler@test.com" };
            _dbContext.Users.AddRange(_adminUser, _regularUser);

            _dbContext.Categories.AddRange(
                new Category { Id = 1, Name = "Islands" },
                new Category { Id = 2, Name = "Unused Category" });

            _dbContext.Destinations.AddRange(
                new Destination
                {
                    Id = 1,
                    Name = "Bali",
                    Country = "Indonesia",
                    CategoryId = 1,
                    OwnerId = "user-1",
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 2,
                    Name = "Old Island",
                    Country = "Greece",
                    CategoryId = 1,
                    OwnerId = "admin-1",
                    IsDeleted = true
                });

            _dbContext.BucketListEntries.Add(new BucketListEntry
            {
                Id = 1,
                DestinationId = 1,
                UserId = "user-1",
                Status = VisitStatus.WantToVisit,
                DateAdded = DateTime.UtcNow
            });

            _dbContext.Reviews.AddRange(
                new Review
                {
                    Id = 1,
                    DestinationId = 1,
                    AuthorId = "user-1",
                    Rating = 5,
                    Comment = "Tropical paradise!",
                    CreatedOn = DateTime.UtcNow.AddDays(-1),
                    IsDeleted = false
                },
                new Review
                {
                    Id = 2,
                    DestinationId = 1,
                    AuthorId = "admin-1",
                    Rating = 2,
                    Comment = "Removed review",
                    CreatedOn = DateTime.UtcNow,
                    IsDeleted = true
                });

            await _dbContext.SaveChangesAsync();

            var storeMock = new Mock<IUserStore<IdentityUser>>();
            _userManagerMock = new Mock<UserManager<IdentityUser>>(
                storeMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            _userManagerMock.Setup(m => m.Users).Returns(_dbContext.Users);
            _userManagerMock
                .Setup(m => m.GetUsersInRoleAsync(RoleConstants.AdministratorRoleName))
                .ReturnsAsync(new List<IdentityUser> { _adminUser });

            _service = new AdminService(
                new DestinationRepository(_dbContext),
                new CategoryRepository(_dbContext),
                new ReviewRepository(_dbContext),
                new BucketListRepository(_dbContext),
                _userManagerMock.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task GetDashboardStatsAsync_SeededData_ComputesAllMetricsAndTopDestinations()
        {
            // Arrange & Act
            AdminDashboardStatsDto stats = await _service.GetDashboardStatsAsync();

            // Assert
            Assert.That(stats.TotalUsers, Is.EqualTo(2));
            Assert.That(stats.ActiveDestinations, Is.EqualTo(1));
            Assert.That(stats.DeletedDestinations, Is.EqualTo(1));
            Assert.That(stats.TopSavedDestinations.Single().Name, Is.EqualTo("Bali"));
        }

        [Test]
        public async Task GetAllDestinationsWithDeletedAsync_MixedDestinations_IncludesSoftDeleted()
        {
            // Arrange & Act
            AdminDestinationItemDto[] all = (await _service.GetAllDestinationsWithDeletedAsync()).ToArray();

            // Assert
            Assert.That(all, Has.Length.EqualTo(2));
            Assert.That(all[0].IsDeleted, Is.False);
            Assert.That(all[1].IsDeleted, Is.True);
        }

        [Test]
        public async Task GetDestinationForAdminEditAsync_SoftDeletedDestination_ReturnsEditDto()
        {
            // Arrange
            int destinationId = 2;

            // Act
            DestinationForEditDto? editDeleted = await _service.GetDestinationForAdminEditAsync(destinationId);

            // Assert
            Assert.That(editDeleted, Is.Not.Null);
            Assert.That(editDeleted!.Name, Is.EqualTo("Old Island"));
        }

        [Test]
        public async Task UpdateDestinationAsAdminAsync_ValidDto_UpdatesDestination()
        {
            // Arrange
            var dto = new UpdateDestinationDto
            {
                Id = 2,
                Name = "  Restored Island  ",
                Country = "Greece",
                CategoryId = 1
            };

            // Act
            bool updated = await _service.UpdateDestinationAsAdminAsync(dto);

            // Assert
            Assert.That(updated, Is.True);
        }

        [Test]
        public async Task SoftDeleteAndRestoreDestinationAsync_ActiveDestination_TogglesSoftDeleteFlag()
        {
            // Arrange
            int destinationId = 1;

            // Act
            bool deleted = await _service.SoftDeleteDestinationAsync(destinationId);
            bool restored = await _service.RestoreDestinationAsync(destinationId);

            // Assert
            Assert.That(deleted, Is.True);
            Assert.That(restored, Is.True);
        }

        [Test]
        public async Task GetAllCategoriesWithCountsAndGetByIdAsync_ValidCategory_ComputesActiveAndTotalCounts()
        {
            // Arrange
            int categoryId = 1;

            // Act
            AdminCategoryItemDto[] allCategories = (await _service.GetAllCategoriesWithCountsAsync()).ToArray();
            AdminCategoryItemDto? islands = await _service.GetCategoryByIdAsync(categoryId);

            // Assert
            Assert.That(allCategories, Has.Length.EqualTo(2));
            Assert.That(islands!.ActiveDestinationsCount, Is.EqualTo(1));
            Assert.That(islands.TotalDestinationsCount, Is.EqualTo(2));
        }

        [Test]
        public async Task CreateAndUpdateCategoryAsync_ValidUniqueNames_PersistChanges()
        {
            // Arrange
            string createdName = "  Safari  ";
            string updatedName = "  Desert  ";

            // Act
            bool created = await _service.CreateCategoryAsync(createdName);
            bool updated = await _service.UpdateCategoryAsync(2, updatedName);

            // Assert
            Assert.That(created, Is.True);
            Assert.That(updated, Is.True);
        }

        [Test]
        public async Task DeleteCategoryAsync_UsedVsUnusedCategory_EnforcesDestinationConstraint()
        {
            // Arrange & Act
            var blockedResult = await _service.DeleteCategoryAsync(1);
            var allowedResult = await _service.DeleteCategoryAsync(2);

            // Assert
            Assert.That(blockedResult.Success, Is.False);
            Assert.That(allowedResult.Success, Is.True);
        }

        [Test]
        public async Task SoftDeleteAndRestoreReviewAsync_ModerationFlow_BlocksDuplicateActiveRestore()
        {
            // Arrange
            AdminReviewItemDto[] allReviews = (await _service.GetAllReviewsWithDeletedAsync()).ToArray();
            Assert.That(allReviews, Has.Length.EqualTo(2));
            bool softDeleted = await _service.SoftDeleteReviewAsync(1);

            _dbContext.Reviews.Add(new Review
            {
                Id = 3,
                DestinationId = 1,
                AuthorId = "user-1",
                Rating = 4,
                Comment = "Replacement review",
                CreatedOn = DateTime.UtcNow
            });
            await _dbContext.SaveChangesAsync();

            // Act
            bool duplicateRestore = await _service.RestoreReviewAsync(1);
            bool validRestore = await _service.RestoreReviewAsync(2);

            // Assert
            Assert.That(softDeleted, Is.True);
            Assert.That(duplicateRestore, Is.False);
            Assert.That(validRestore, Is.True);
        }

        [Test]
        public async Task GetAllUsersAsync_ExistingUsers_MapsRolesAndActivityCounts()
        {
            // Arrange & Act
            AdminUserItemDto[] users = (await _service.GetAllUsersAsync()).ToArray();

            // Assert
            Assert.That(users, Has.Length.EqualTo(2));
            Assert.That(users.Single(u => u.Id == "admin-1").IsAdministrator, Is.True);
            Assert.That(users.Single(u => u.Id == "user-1").ReviewsCount, Is.EqualTo(1));
        }

        [Test]
        public async Task ToggleAdminRoleAsync_SelfDemotionAttempt_ReturnsFailure()
        {
            // Arrange
            string adminId = "admin-1";

            // Act
            var result = await _service.ToggleAdminRoleAsync(adminId, adminId);

            // Assert
            Assert.That(result.Success, Is.False);
        }

        [Test]
        public async Task ToggleAdminRoleAsync_RegularUser_PromotesToAdministrator()
        {
            // Arrange
            _userManagerMock.Setup(m => m.FindByIdAsync("user-1")).ReturnsAsync(_regularUser);
            _userManagerMock.Setup(m => m.IsInRoleAsync(_regularUser, RoleConstants.AdministratorRoleName))
                .ReturnsAsync(false);
            _userManagerMock.Setup(m => m.AddToRoleAsync(_regularUser, RoleConstants.AdministratorRoleName))
                .ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(m => m.IsInRoleAsync(_regularUser, RoleConstants.UserRoleName))
                .ReturnsAsync(true);

            // Act
            var promoted = await _service.ToggleAdminRoleAsync("user-1", "admin-1");

            // Assert
            Assert.That(promoted.Success, Is.True);
        }
    }
}
