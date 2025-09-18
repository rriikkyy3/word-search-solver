using Microsoft.AspNetCore.Mvc;
using WordSearch.Api.DTOs;
using WordSearch.Api.Services;

namespace WordSearch.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WordSearchController : ControllerBase
    {
        private readonly IWordSearchService _wordSearchService;

        public WordSearchController(IWordSearchService wordSearchService)
        {
            _wordSearchService = wordSearchService;
        }

        [HttpPost("solve")]
        public IActionResult Solve([FromBody] WordSearchRequest request)
        {
            if (request == null || request.Words == null || request.Puzzle == null)
            {
                return BadRequest("La solicitud no es válida o está incompleta.");
            }

            var response = _wordSearchService.Solve(request);

            return Ok(response);
        }
    }
}