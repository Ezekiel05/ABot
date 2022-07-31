using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class PatternController : BaseController
    {
        private readonly IPatternService _patternService;

        public PatternController
        (
            IPatternService patternService
        )
        {
            _patternService = patternService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            IList<Pattern> result = await _patternService.GetAll();

            return Ok(result);
        }

        [HttpPost]
        [Route("paginated")]
        public async Task<IActionResult> GetAllPaginated([FromBody] DTO.Pagination.PaginationOptions options)
        {
            DTO.Pagination.PaginationResult result = await _patternService.GetAllPaginated(options);

            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Pattern result = await _patternService.Get(id);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Pattern pattern)
        {
            Pattern savedEntry = await _patternService.Save(pattern);

            return Ok(savedEntry);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _patternService.Delete(id);

            return Ok(isDeleted);
        }
    }
}
