using System.Security.Claims;
using BucketListTravel.Attributes;
using BucketListTravel.Common;
using Microsoft.AspNetCore.Mvc;
using static BucketListTravel.Common.RoleConstants;

namespace BucketListTravel.Areas.Admin.Controllers
{
    [Area(AdminAreaName)]
    [AdminOnly]
    public abstract class AdminBaseController : Controller
    {
        protected string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}

