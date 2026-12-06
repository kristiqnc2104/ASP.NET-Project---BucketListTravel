using BucketListTravel.ViewModels.Reviews;

namespace BucketListTravel.ViewModels.Destinations
{
    public class DestinationDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Country { get; set; } = null!;

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public string CategoryName { get; set; } = null!;

        public bool IsInBucketList { get; set; }

        public double AverageRating { get; set; }

        public int ReviewsCount { get; set; }

        public bool HasUserReviewed { get; set; }

        public IEnumerable<ReviewItemViewModel> Reviews { get; set; } = new List<ReviewItemViewModel>();
    }
}
