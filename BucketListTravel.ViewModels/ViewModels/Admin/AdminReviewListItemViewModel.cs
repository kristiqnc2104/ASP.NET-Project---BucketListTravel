namespace BucketListTravel.ViewModels.Admin
{
    public class AdminReviewListItemViewModel
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public bool IsDestinationDeleted { get; set; }

        public string AuthorName { get; set; } = null!;

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public string CreatedOn { get; set; } = null!;

        public bool IsDeleted { get; set; }
    }
}

