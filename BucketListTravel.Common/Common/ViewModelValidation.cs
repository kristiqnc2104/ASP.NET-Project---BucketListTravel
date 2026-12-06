namespace BucketListTravel.Common
{
    public static class ViewModelValidation
    {
        //Error messages for validation of the Destination and BucketListEntry viewModels
        public const string ViewModelDestinationNameRequiredErrorMessage = "Destination name is required.";
        public const string ViewModelDestinationCountryRequiredErrorMessage = "Destination country is required.";
        public const string ViewModelDestinationCategoryRequiredErrorMessage = "Category is required.";
        public const string ViewModelDestinationCategoryNotFoundErrorMessage = "The selected category does not exist.";
        public const string ViewModelBucketListEntryStatusRequiredErrorMessage = "Status is required.";
        public const string ViewModelPlannedDateRequiredErrorMessage = "A planned date is required when the status is Planned.";
        public const string ViewModelPlannedDateInPastErrorMessage = "The planned date cannot be in the past.";
        public const string ViewModelDestinationImageUrlMaxLengthErrorMessage = "The image URL cannot exceed {1} characters.";
        public const string ViewModelDestinationImageUrlInvalidErrorMessage = "The image URL is not valid.";
        public const string ViewModelDestinationAlreadyExistsErrorMessage = "A destination with this name in the same country already exists.";

        //Error messages for validation of Review viewModels
        public const string ViewModelReviewRatingRangeErrorMessage = "Rating must be between {1} and {2}.";
        public const string ViewModelReviewCommentRequiredErrorMessage = "Review comment is required.";
        public const string ViewModelReviewCommentLengthErrorMessage = "Comment must be between {2} and {1} characters.";
        public const string ViewModelReviewCommentWhitespaceErrorMessage = "Comment must contain at least 5 non-whitespace characters.";
        public const string ViewModelReviewAlreadyExistsErrorMessage = "You have already reviewed this destination.";

        //Error messages for validation of ChecklistItem viewModels
        public const string ViewModelChecklistItemTitleRequiredErrorMessage = "Task title is required.";
        public const string ViewModelChecklistItemTitleLengthErrorMessage = "Task title must be between {2} and {1} characters.";
        public const string ViewModelChecklistItemTitleWhitespaceErrorMessage = "Task title must contain at least 2 non-whitespace characters.";
        public const string ViewModelChecklistItemDuplicateErrorMessage = "This task is already in your checklist.";

        //Error messages for validation of Category viewModels
        public const string ViewModelCategoryNameRequiredErrorMessage = "Category name is required.";
        public const string ViewModelCategoryNameLengthErrorMessage = "Category name must be between {2} and {1} characters.";
        public const string ViewModelCategoryAlreadyExistsErrorMessage = "A category with this name already exists.";
        public const string ViewModelCategoryHasDestinationsErrorMessage = "Cannot delete a category that still has destinations assigned to it.";
    }
}
