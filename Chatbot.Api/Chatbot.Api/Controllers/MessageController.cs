using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;

namespace Chatbot.Api.Controllers
{
    public class MessageController : BaseController
    {
        private readonly IMessageService _messageService;

        public MessageController
        (
            IMessageService messageService
        )
        {
            _messageService = messageService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            IList<Message> messages = await _messageService.GetAll();

            return Ok(messages);
        }

        [HttpGet]
        [Route("({startDate})-({endDate})")]
        public async Task<IActionResult> Get(string startDate, string endDate)
        {
            string decodedStartDate = HttpUtility.UrlDecode(startDate);
            DateTime parsedStartDate = DateTime.Parse(decodedStartDate);

            string decodedEndDate = HttpUtility.UrlDecode(endDate);
            DateTime parsedEndDate = DateTime.Parse(decodedEndDate).AddDays(1).AddMilliseconds(-1);

            IList<Message> messages = await _messageService.GetByDateRange(parsedStartDate, parsedEndDate);

            return Ok(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Message message)
        {
            Message savedEntry = await _messageService.Save(message);

            return Ok(savedEntry);
        }

        [HttpPost]
        [Route("paginated")]
        public async Task<IActionResult> PaginationAll([FromBody] DTO.Pagination.PaginationOptions options)
        {
            DTO.Pagination.PaginationResult result = await _messageService.GetAllPaginated(options);

            return Ok(result);
        }

        [HttpPost]
        [Route("({startDate})-({endDate})")]
        public async Task<IActionResult> Pagination(string startDate, string endDate, [FromBody] DTO.Pagination.PaginationOptions options)
        {
            string decodedStartDate = HttpUtility.UrlDecode(startDate);
            DateTime parsedStartDate = DateTime.Parse(decodedStartDate);

            string decodedEndDate = HttpUtility.UrlDecode(endDate);
            DateTime parsedEndDate = DateTime.Parse(decodedEndDate).AddDays(1).AddMilliseconds(-1);

            DTO.Pagination.PaginationResult result = await _messageService.GetByDateRangePaginated(parsedStartDate, parsedEndDate, options);

            return Ok(result);
        }
    }
}
