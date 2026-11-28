namespace BucketListTravel.Services.DTOs
{
    public class CreateReviewDto
    {
        public int DestinationId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;
    }
}

