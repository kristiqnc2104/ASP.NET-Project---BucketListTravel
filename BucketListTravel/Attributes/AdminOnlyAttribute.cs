using BucketListTravel.Common;
using Microsoft.AspNetCore.Authorization;
using static BucketListTravel.Common.RoleConstants;

namespace BucketListTravel.Attributes
{
    public class AdminOnlyAttribute : AuthorizeAttribute
    {
        public AdminOnlyAttribute()
        {
            Roles = AdministratorRoleName;
        }
    }
}

