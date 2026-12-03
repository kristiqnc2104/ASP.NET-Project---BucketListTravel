namespace BucketListTravel.ViewModels.Admin
{
    public class AdminCategoryListItemViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public int ActiveDestinationsCount { get; set; }

        public int TotalDestinationsCount { get; set; }
    }
}

