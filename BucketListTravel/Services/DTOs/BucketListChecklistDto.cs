namespace BucketListTravel.Services.DTOs
{
    public class BucketListChecklistDto
    {
        public int BucketListEntryId { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public string Country { get; set; } = null!;

        public IEnumerable<ChecklistItemDto> Items { get; set; } = new List<ChecklistItemDto>();
    }
}

