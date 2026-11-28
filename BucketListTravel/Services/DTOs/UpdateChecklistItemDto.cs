namespace BucketListTravel.Services.DTOs
{
    public class UpdateChecklistItemDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public bool IsCompleted { get; set; }
    }
}

