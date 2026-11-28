namespace BucketListTravel.Services.DTOs
{
    public class ReviewForEditDto
    {
        public int Id { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;
    }
}

