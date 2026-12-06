namespace BucketListTravel.Services.DTOs
{
    public class CreateChecklistItemDto
    {
        public int BucketListEntryId { get; set; }

        public string Title { get; set; } = null!;
    }
}

