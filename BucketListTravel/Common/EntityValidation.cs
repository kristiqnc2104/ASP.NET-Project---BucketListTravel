namespace BucketListTravel.Common
{
    public static class EntityValidation
    {
        //Category
        public const int CategoryNameMinLength = 2;
        public const int CategoryNameMaxLength = 50;

        //BucketListEntry
        public const int BucketListEntryNotesMaxLength = 500;

        //Destination
        public const int DestinationNameMaxLength = 100;
        public const int DestinationCountryMaxLength = 100;
        public const int DestinationDescriptionMaxLength = 1000;
        public const int DestinationImageUrlMaxLength = 2048;

        //Review
        public const int ReviewRatingMinValue = 1;
        public const int ReviewRatingMaxValue = 5;
        public const int ReviewCommentMinLength = 5;
        public const int ReviewCommentMaxLength = 500;

        //ChecklistItem
        public const int ChecklistItemTitleMinLength = 2;
        public const int ChecklistItemTitleMaxLength = 150;
    }
}
