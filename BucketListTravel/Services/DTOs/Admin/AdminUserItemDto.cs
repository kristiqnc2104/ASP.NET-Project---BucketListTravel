namespace BucketListTravel.Services.DTOs.Admin
{
    public class AdminUserItemDto
    {
        public string Id { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsAdministrator { get; set; }

        public int CreatedDestinationsCount { get; set; }

        public int ReviewsCount { get; set; }

        public int BucketListCount { get; set; }
    }
}

