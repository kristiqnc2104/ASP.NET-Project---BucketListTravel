namespace BucketListTravel.Services.DTOs
{
    public class DestinationSuggestionDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Country { get; set; } = null!;

        public string CategoryName { get; set; } = null!;

        public double AverageRating { get; set; }
    }
}

