namespace BucketListTravel.ViewModels.ChecklistItems
{
    public class ChecklistItemViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public bool IsCompleted { get; set; }
    }
}

