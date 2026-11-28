using System.ComponentModel.DataAnnotations;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.ViewModels.ChecklistItems
{
    public class EditChecklistItemViewModel
    {
        public int Id { get; set; }

        public int BucketListEntryId { get; set; }

        public string? DestinationName { get; set; }

        [Required(ErrorMessage = ViewModelChecklistItemTitleRequiredErrorMessage)]
        [StringLength(ChecklistItemTitleMaxLength, MinimumLength = ChecklistItemTitleMinLength, ErrorMessage = ViewModelChecklistItemTitleLengthErrorMessage)]
        [Display(Name = "Task title")]
        public string Title { get; set; } = null!;

        [Display(Name = "Completed")]
        public bool IsCompleted { get; set; }
    }
}

