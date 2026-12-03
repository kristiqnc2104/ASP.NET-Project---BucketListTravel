namespace BucketListTravel.Services.DTOs.Admin
{
    public class AdminDestinationItemDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public string? OwnerName { get; set; }

        public bool IsDeleted { get; set; }

        public int ReviewsCount { get; set; }

        public int BucketListCount { get; set; }
    }
}

