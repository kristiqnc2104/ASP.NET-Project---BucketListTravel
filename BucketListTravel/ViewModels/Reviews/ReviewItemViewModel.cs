namespace BucketListTravel.ViewModels.Reviews
{
    public class ReviewItemViewModel
    {
        public int Id { get; set; }

        public string AuthorName { get; set; } = null!;

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public string CreatedOn { get; set; } = null!;

        public bool IsOwner { get; set; }
    }
}

