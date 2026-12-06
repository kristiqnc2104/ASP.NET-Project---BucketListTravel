using System.ComponentModel.DataAnnotations;

namespace BucketListTravel.Common.Enums
{
    public enum DestinationSorting
    {
        [Display(Name = "Name (A–Z)")]
        NameAscending = 0,

        [Display(Name = "Name (Z–A)")]
        NameDescending = 1,

        [Display(Name = "Country (A–Z)")]
        CountryAscending = 2,

        [Display(Name = "Highest rated")]
        RatingDescending = 3,

        [Display(Name = "Most reviewed")]
        MostReviewed = 4
    }
}

