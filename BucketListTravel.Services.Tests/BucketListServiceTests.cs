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
    public class BucketListServiceTests
    {
        private BucketListTravelDbContext _dbContext = null!;
        private BucketListService _service = null!;

        [SetUp]
        public async Task SetUp()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<BucketListTravelDbContext>()
                .UseInMemoryDatabase($"BucketListTestDb_{Guid.NewGuid():N}")
                .Options;

            _dbContext = new BucketListTravelDbContext(options);

            _dbContext.Users.AddRange(
                new IdentityUser { Id = "user-1", UserName = "alice" },
                new IdentityUser { Id = "user-2", UserName = "bob" });

            _dbContext.Categories.Add(new Category { Id = 1, Name = "Cities" });

            _dbContext.Destinations.AddRange(
                new Destination { Id = 1, Name = "Tokyo", Country = "Japan", CategoryId = 1 },
                new Destination { Id = 2, Name = "Lisbon", Country = "Portugal", CategoryId = 1 });

            _dbContext.BucketListEntries.Add(new BucketListEntry
            {
                Id = 1,
                DestinationId = 1,
                UserId = "user-1",
                Status = VisitStatus.WantToVisit,
                Notes = "Spring cherry blossoms",
                DateAdded = DateTime.UtcNow.AddDays(-1)
            });

            _dbContext.ChecklistItems.AddRange(
                new ChecklistItem { Id = 1, BucketListEntryId = 1, Title = "Book flight", IsCompleted = true },
                new ChecklistItem { Id = 2, BucketListEntryId = 1, Title = "Reserve hotel", IsCompleted = false });

            await _dbContext.SaveChangesAsync();

            _service = new BucketListService(
                new BucketListRepository(_dbContext),
                new DestinationRepository(_dbContext));
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task AddAsync_ValidDestinationAndUser_AddsEntryWithWantToVisitStatus()
        {
            // Arrange
            int destinationId = 2;
            string userId = "user-1";

            // Act
            bool added = await _service.AddAsync(destinationId, userId);

            // Assert
            Assert.That(added, Is.True);
            BucketListEntry? saved = await _dbContext.BucketListEntries
                .FirstOrDefaultAsync(e => e.DestinationId == 2 && e.UserId == "user-1");
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.Status, Is.EqualTo(VisitStatus.WantToVisit));
        }

        [Test]
        public async Task AddAsync_AlreadyInBucketList_ReturnsFalse()
        {
            // Arrange
            int destinationId = 1;
            string userId = "user-1";

            // Act
            bool added = await _service.AddAsync(destinationId, userId);

            // Assert
            Assert.That(added, Is.False);
        }

        [Test]
        public async Task GetAllAsync_ValidUser_ReturnsPaginatedEntriesWithChecklistCounts()
        {
            // Arrange
            string userId = "user-1";

            // Act
            PagedResultDto<BucketListEntryDto> result = await _service.GetAllAsync(userId, 1, 6);

            // Assert
            Assert.That(result.TotalCount, Is.EqualTo(1));
            BucketListEntryDto entry = result.Items.Single();
            Assert.That(entry.DestinationName, Is.EqualTo("Tokyo"));
            Assert.That(entry.CompletedChecklistItemsCount, Is.EqualTo(1));
            Assert.That(entry.TotalChecklistItemsCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetForEditAsync_UserIsOwner_ReturnsEntryDto()
        {
            // Arrange
            int entryId = 1;
            string userId = "user-1";

            // Act
            BucketListEntryForEditDto? owned = await _service.GetForEditAsync(entryId, userId);

            // Assert
            Assert.That(owned, Is.Not.Null);
            Assert.That(owned!.DestinationName, Is.EqualTo("Tokyo"));
        }

        [Test]
        public async Task GetForEditAsync_UserIsNotOwner_ReturnsNull()
        {
            // Arrange
            int entryId = 1;
            string userId = "user-2";

            // Act
            BucketListEntryForEditDto? result = await _service.GetForEditAsync(entryId, userId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task UpdateAsync_PlannedWithFutureDate_SavesStatusAndPlannedDate()
        {
            // Arrange
            DateTime futureDate = DateTime.Today.AddDays(30);
            var dto = new UpdateBucketListEntryDto
            {
                Id = 1,
                Status = VisitStatus.Planned,
                PlannedDate = futureDate,
                Notes = "  Visit Shibuya  "
            };

            // Act
            bool result = await _service.UpdateAsync(dto, "user-1");

            // Assert
            Assert.That(result, Is.True);
            BucketListEntry updated = await _dbContext.BucketListEntries.FirstAsync(e => e.Id == 1);
            Assert.That(updated.PlannedDate, Is.EqualTo(futureDate));
            Assert.That(updated.Notes, Is.EqualTo("Visit Shibuya"));
        }

        [Test]
        public async Task UpdateAsync_PlannedWithPastDate_ReturnsFalse()
        {
            // Arrange
            var dto = new UpdateBucketListEntryDto
            {
                Id = 1,
                Status = VisitStatus.Planned,
                PlannedDate = DateTime.Today.AddDays(-1)
            };

            // Act
            bool result = await _service.UpdateAsync(dto, "user-1");

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveAsync_UserIsOwner_RemovesEntryAndReturnsTrue()
        {
            // Arrange
            int destinationId = 1;
            string userId = "user-1";

            // Act
            bool removed = await _service.RemoveAsync(destinationId, userId);

            // Assert
            Assert.That(removed, Is.True);
            Assert.That(await _dbContext.BucketListEntries.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task RemoveAsync_UserIsNotOwner_ReturnsFalse()
        {
            // Arrange
            int destinationId = 1;
            string userId = "user-2";

            // Act
            bool removed = await _service.RemoveAsync(destinationId, userId);

            // Assert
            Assert.That(removed, Is.False);
        }
    }
}
