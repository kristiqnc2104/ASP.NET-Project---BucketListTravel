namespace BucketListTravel.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }

        public int ActiveDestinations { get; set; }

        public int DeletedDestinations { get; set; }

        public int TotalCategories { get; set; }

        public int TotalBucketListSaves { get; set; }

        public int ActiveReviews { get; set; }

        public int DeletedReviews { get; set; }

        public IEnumerable<TopDestinationStatViewModel> TopSavedDestinations { get; set; } = new List<TopDestinationStatViewModel>();
    }
}

