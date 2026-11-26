using BucketListTravel.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;

namespace BucketListTravel.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error([FromQuery] int? statusCode, [FromRoute] int? id)
        {
            // No status code means we got here from the exception handler (unhandled exception).
            int code = statusCode ?? id ?? StatusCodes.Status500InternalServerError;

            var model = new ErrorViewModel
            {
                StatusCode = code,
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            };

            return code switch
            {
                StatusCodes.Status400BadRequest => View("~/Views/Shared/Errors/BadRequest.cshtml", model),
                StatusCodes.Status404NotFound => View("~/Views/Shared/Errors/NotFound.cshtml", model),
                StatusCodes.Status500InternalServerError => View("~/Views/Shared/Errors/InternalServerError.cshtml", model),
                _ => View(model)
            };
        }
    }
}
