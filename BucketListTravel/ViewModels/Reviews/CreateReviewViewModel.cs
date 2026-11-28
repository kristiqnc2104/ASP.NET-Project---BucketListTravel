using System.ComponentModel.DataAnnotations;
using static BucketListTravel.Common.EntityValidation;
using static BucketListTravel.Common.ViewModelValidation;

namespace BucketListTravel.ViewModels.Reviews
{
    public class CreateReviewViewModel
    {
        public int DestinationId { get; set; }

        public string? DestinationName { get; set; }

        [Range(ReviewRatingMinValue, ReviewRatingMaxValue, ErrorMessage = ViewModelReviewRatingRangeErrorMessage)]
        public int Rating { get; set; } = ReviewRatingMaxValue;

        [Required(ErrorMessage = ViewModelReviewCommentRequiredErrorMessage)]
        [StringLength(ReviewCommentMaxLength, MinimumLength = ReviewCommentMinLength, ErrorMessage = ViewModelReviewCommentLengthErrorMessage)]
        public string Comment { get; set; } = null!;
    }
}

