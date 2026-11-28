namespace BucketListTravel.Services.DTOs
{
    public class ChecklistItemForEditDto
    {
        public int Id { get; set; }

        public int BucketListEntryId { get; set; }

        public string DestinationName { get; set; } = null!;

        public string Title { get; set; } = null!;

        public bool IsCompleted { get; set; }
    }
}

