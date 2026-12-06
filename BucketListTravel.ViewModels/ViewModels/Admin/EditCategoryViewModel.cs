using System.ComponentModel.DataAnnotations;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.ViewModels.Admin
{
    public class EditCategoryViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = ViewModelCategoryNameRequiredErrorMessage)]
        [StringLength(CategoryNameMaxLength, MinimumLength = CategoryNameMinLength, ErrorMessage = ViewModelCategoryNameLengthErrorMessage)]
        [Display(Name = "Category name")]
        public string Name { get; set; } = null!;
    }
}

