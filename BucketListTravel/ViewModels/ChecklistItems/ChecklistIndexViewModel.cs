namespace BucketListTravel.ViewModels.ChecklistItems
{
    public class ChecklistIndexViewModel
    {
        public int BucketListEntryId { get; set; }

        public int DestinationId { get; set; }

        public string DestinationName { get; set; } = null!;

        public string Country { get; set; } = null!;

        public IEnumerable<ChecklistItemViewModel> Items { get; set; } = new List<ChecklistItemViewModel>();

        public int CompletedCount => Items.Count(i => i.IsCompleted);

        public int TotalCount => Items.Count();

        public CreateChecklistItemViewModel NewItem { get; set; } = new CreateChecklistItemViewModel();
    }
}

