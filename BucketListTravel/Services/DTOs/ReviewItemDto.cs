namespace BucketListTravel.Services.DTOs
{
    public class ReviewItemDto
    {
        public int Id { get; set; }

        public string AuthorId { get; set; } = null!;

        public string AuthorName { get; set; } = null!;

        public int Rating { get; set; }

        public string Comment { get; set; } = null!;

        public DateTime CreatedOn { get; set; }
    }
}

