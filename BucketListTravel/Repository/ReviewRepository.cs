using BucketListTravel.Data;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository.Common;
using BucketListTravel.Repository.Contracts;

namespace BucketListTravel.Repository
{
    public class ReviewRepository : BaseSoftDeletableRepository<Review>, IReviewRepository
    {
        public ReviewRepository(BucketListTravelDbContext context) 
            : base(context)
        {
        }
    }
}
