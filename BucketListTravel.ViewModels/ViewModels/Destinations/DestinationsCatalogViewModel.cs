using BucketListTravel.Common.Enums;
using BucketListTravel.ViewModels.Common;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BucketListTravel.ViewModels.Destinations
{
    public class DestinationsCatalogViewModel : PaginatedViewModel<AllDestinationsIndexViewModel>
    {
        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public string? Country { get; set; }

        public DestinationSorting SortBy { get; set; } = DestinationSorting.NameAscending;

        public int TotalMatchingDestinations { get; set; }

        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(SearchTerm) ||
            CategoryId.HasValue ||
            !string.IsNullOrWhiteSpace(Country) ||
            SortBy != DestinationSorting.NameAscending;

        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

        public IEnumerable<SelectListItem> Countries { get; set; } = new List<SelectListItem>();
    }
}

