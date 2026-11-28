namespace BucketListTravel.Services.DTOs
{
    public class ChecklistItemDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public bool IsCompleted { get; set; }
    }
}

