using System.ComponentModel.DataAnnotations;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.ViewModels.ChecklistItems
{
    public class CreateChecklistItemViewModel
    {
        public int BucketListEntryId { get; set; }

        [Required(ErrorMessage = ViewModelChecklistItemTitleRequiredErrorMessage)]
        [StringLength(ChecklistItemTitleMaxLength, MinimumLength = ChecklistItemTitleMinLength, ErrorMessage = ViewModelChecklistItemTitleLengthErrorMessage)]
        public string Title { get; set; } = null!;
    }
}

