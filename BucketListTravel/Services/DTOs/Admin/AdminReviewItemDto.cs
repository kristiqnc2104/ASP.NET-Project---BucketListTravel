namespace BucketListTravel.Services.DTOs.Admin
{
    public class AdminReviewItemDto
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public bool IsDestinationDeleted { get; set; }

        public string AuthorName { get; set; } = null!;

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public DateTime CreatedOn { get; set; }

        public bool IsDeleted { get; set; }
    }
}

