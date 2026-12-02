using BucketListTravel.Common.Enums;

namespace BucketListTravel.Services.DTOs
{
    public class DestinationFilterDto
    {
        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public string? Country { get; set; }

        public DestinationSorting SortBy { get; set; } = DestinationSorting.NameAscending;

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 6;
    }
}

