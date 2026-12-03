namespace BucketListTravel.ViewModels.Admin
{
    public class AdminDestinationListItemViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public string OwnerDisplay { get; set; } = null!;

        public bool IsDeleted { get; set; }

        public int ReviewsCount { get; set; }

        public int BucketListCount { get; set; }
    }
}

