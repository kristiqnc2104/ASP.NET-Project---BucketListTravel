using BucketListTravel.Data;
using BucketListTravel.Data.Models;
using BucketListTravel.Repository.Common;
using BucketListTravel.Repository.Contracts;

namespace BucketListTravel.Repository
{
    public class ChecklistItemRepository : BaseRepository<ChecklistItem>, IChecklistItemRepository
    {
        public ChecklistItemRepository(BucketListTravelDbContext context)
            : base(context)
        {
        }
    }
}
