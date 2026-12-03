namespace BucketListTravel.ViewModels.Admin
{
    public class TopDestinationStatViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public int BucketListCount { get; set; }

        public double AverageRating { get; set; }
    }
}

