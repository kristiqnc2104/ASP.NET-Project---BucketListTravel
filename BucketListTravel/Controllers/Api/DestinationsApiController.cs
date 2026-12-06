using BucketListTravel.Services.DTOs;
using BucketListTravel.Services.Interfaces;
using BucketListTravel.ViewModels.Destinations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using static BucketListTravel.Common.UIConstants;

namespace BucketListTravel.Controllers.Api
{
    [ApiController]
    [AllowAnonymous]
    [EnableCors(PublicApiCorsPolicyName)]
    [Route("api/destinations")]
    public class DestinationsApiController : ControllerBase
    {
        public const string PublicApiCorsPolicyName = "PublicApiCorsPolicy";

        private readonly IDestinationService _destinationService;

        public DestinationsApiController(IDestinationService destinationService)
        {
            _destinationService = destinationService;
        }

        [HttpGet("suggestions")]
        [ProducesResponseType(typeof(IEnumerable<DestinationSuggestionViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<DestinationSuggestionViewModel>>> GetSuggestions([FromQuery] string? term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Ok(Array.Empty<DestinationSuggestionViewModel>());
            }

            string trimmedTerm = term.Trim();
            if (trimmedTerm.Length > SearchTermMaxLength)
            {
                return BadRequest();
            }

            IEnumerable<DestinationSuggestionDto> suggestions =
                await _destinationService.GetSearchSuggestionsAsync(trimmedTerm, MaxSearchSuggestions);

            IEnumerable<DestinationSuggestionViewModel> response = suggestions.Select(s => new DestinationSuggestionViewModel
            {
                Id = s.Id,
                Name = s.Name,
                Country = s.Country,
                CategoryName = s.CategoryName,
                AverageRating = s.AverageRating
            });

            return Ok(response);
        }
    }
}
