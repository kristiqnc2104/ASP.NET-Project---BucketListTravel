namespace BucketListTravel.Services.DTOs
{
    public class UpdateReviewDto
    {
        public int Id { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;
    }
}

