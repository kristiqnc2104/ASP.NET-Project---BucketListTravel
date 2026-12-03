namespace BucketListTravel.Services.DTOs.Admin
{
    public class AdminCategoryItemDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int ActiveDestinationsCount { get; set; }

        public int TotalDestinationsCount { get; set; }
    }
}

