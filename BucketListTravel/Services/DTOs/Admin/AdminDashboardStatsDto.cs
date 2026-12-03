namespace BucketListTravel.Services.DTOs.Admin
{
    public class AdminDashboardStatsDto
    {
        public int TotalUsers { get; set; }

        public int ActiveDestinations { get; set; }

        public int DeletedDestinations { get; set; }

        public int TotalCategories { get; set; }

        public int TotalBucketListSaves { get; set; }

        public int ActiveReviews { get; set; }

        public int DeletedReviews { get; set; }

        public IEnumerable<TopDestinationStatDto> TopSavedDestinations { get; set; } = new List<TopDestinationStatDto>();
    }
}
