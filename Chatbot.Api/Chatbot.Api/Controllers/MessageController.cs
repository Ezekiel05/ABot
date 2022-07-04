using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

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

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Message message)
        {
            bool isSaved = await _messageService.Save(message);

            return Ok(isSaved);
        }
    }
}
