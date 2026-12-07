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
    public class ChecklistServiceTests
    {
        private BucketListTravelDbContext _dbContext = null!;
        private ChecklistService _service = null!;

        [SetUp]
        public async Task SetUp()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<BucketListTravelDbContext>()
                .UseInMemoryDatabase($"ChecklistTestDb_{Guid.NewGuid():N}")
                .Options;

            _dbContext = new BucketListTravelDbContext(options);

            _dbContext.Users.AddRange(
                new IdentityUser { Id = "user-1", UserName = "alice" },
                new IdentityUser { Id = "user-2", UserName = "bob" });

            _dbContext.Categories.Add(new Category { Id = 1, Name = "Adventure" });
            _dbContext.Destinations.Add(new Destination
            {
                Id = 1,
                Name = "Patagonia",
                Country = "Argentina",
                CategoryId = 1
            });

            _dbContext.BucketListEntries.Add(new BucketListEntry
            {
                Id = 1,
                DestinationId = 1,
                UserId = "user-1",
                Status = VisitStatus.Planned,
                PlannedDate = DateTime.Today.AddMonths(2),
                DateAdded = DateTime.UtcNow
            });

            _dbContext.ChecklistItems.AddRange(
                new ChecklistItem { Id = 1, BucketListEntryId = 1, Title = "Pack boots", IsCompleted = true },
                new ChecklistItem { Id = 2, BucketListEntryId = 1, Title = "Buy travel insurance", IsCompleted = false });

            await _dbContext.SaveChangesAsync();

            _service = new ChecklistService(
                new ChecklistItemRepository(_dbContext),
                new BucketListRepository(_dbContext));
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task GetChecklistAsync_ValidOwnedEntry_ReturnsUncompletedItemsFirst()
        {
            // Arrange
            int bucketListEntryId = 1;
            string userId = "user-1";

            // Act
            BucketListChecklistDto? checklist = await _service.GetChecklistAsync(bucketListEntryId, userId);

            // Assert
            Assert.That(checklist, Is.Not.Null);
            ChecklistItemDto[] items = checklist!.Items.ToArray();
            Assert.That(items[0].Title, Is.EqualTo("Buy travel insurance"));
            Assert.That(items[1].Title, Is.EqualTo("Pack boots"));
        }

        [Test]
        public async Task AddAsync_ValidInputForOwnedEntry_PersistsTrimmedUncompletedItem()
        {
            // Arrange
            var dto = new CreateChecklistItemDto
            {
                BucketListEntryId = 1,
                Title = "  Book mountain guide  "
            };

            // Act
            bool added = await _service.AddAsync(dto, "user-1");

            // Assert
            Assert.That(added, Is.True);
            ChecklistItem? saved = await _dbContext.ChecklistItems
                .FirstOrDefaultAsync(i => i.Title == "Book mountain guide");
            Assert.That(saved, Is.Not.Null);
        }

        [Test]
        public async Task AddAsync_ForeignBucketListEntry_ReturnsFalse()
        {
            // Arrange
            var dto = new CreateChecklistItemDto
            {
                BucketListEntryId = 1,
                Title = "Unauthorized task"
            };

            // Act
            bool added = await _service.AddAsync(dto, "user-2");

            // Assert
            Assert.That(added, Is.False);
        }

        [Test]
        public async Task GetForEditAsync_OwnedItem_ReturnsEditDto()
        {
            // Arrange
            int itemId = 2;
            string userId = "user-1";

            // Act
            ChecklistItemForEditDto? editDto = await _service.GetForEditAsync(itemId, userId);

            // Assert
            Assert.That(editDto, Is.Not.Null);
            Assert.That(editDto!.DestinationName, Is.EqualTo("Patagonia"));
        }

        [Test]
        public async Task UpdateAsync_ValidInputByOwner_UpdatesItemAndReturnsEntryId()
        {
            // Arrange
            var dto = new UpdateChecklistItemDto
            {
                Id = 2,
                Title = "  Full travel insurance  ",
                IsCompleted = true
            };

            // Act
            int? entryId = await _service.UpdateAsync(dto, "user-1");

            // Assert
            Assert.That(entryId, Is.EqualTo(1));
            ChecklistItem updated = await _dbContext.ChecklistItems.FirstAsync(i => i.Id == 2);
            Assert.That(updated.IsCompleted, Is.True);
        }

        [Test]
        public async Task ToggleCompletedAsync_OwnedItem_FlipsCompletionStatus()
        {
            // Arrange
            int itemId = 2;
            string userId = "user-1";

            // Act
            bool? toggled = await _service.ToggleCompletedAsync(itemId, userId);

            // Assert
            Assert.That(toggled, Is.True);
        }

        [Test]
        public async Task DeleteAsync_OwnedItem_HardDeletesAndReturnsEntryId()
        {
            // Arrange
            int itemId = 2;
            string userId = "user-1";

            // Act
            int? deletedEntryId = await _service.DeleteAsync(itemId, userId);

            // Assert
            Assert.That(deletedEntryId, Is.EqualTo(1));
            Assert.That(await _dbContext.ChecklistItems.CountAsync(), Is.EqualTo(1));
        }
    }
}
