using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class FeedbackController : BaseController
    {
        private readonly IFeedbackService _feedbackService;

        public FeedbackController
        (
            IFeedbackService feedbackService
        )
        {
            _feedbackService = feedbackService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            IList<Feedback> results = await _feedbackService.GetAll();

            return Ok(results);
        }

        [HttpPost]
        [Route("paginated")]
        public async Task<IActionResult> GetAllPaginated([FromBody] DTO.Pagination.PaginationOptions options)
        {
            DTO.Pagination.PaginationResult results = await _feedbackService.GetAllPaginated(options);

            return Ok(results);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Feedback result = await _feedbackService.Get(id);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Feedback feedback)
        {
            Feedback savedEntry = await _feedbackService.Save(feedback);

            return Ok(savedEntry);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _feedbackService.Delete(id);

            return Ok(isDeleted);
        }
    }
}
