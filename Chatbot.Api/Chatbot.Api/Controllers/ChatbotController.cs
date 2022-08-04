using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class ChatbotController : BaseController
    {
        private readonly IChatbotService _chatbotService;

        public ChatbotController
        (
            IChatbotService chatbotService
        )
        {
            _chatbotService = chatbotService;
        }

        [HttpGet]
        [Route("restart")]
        public async Task<IActionResult> Restart()
        {
            await _chatbotService.Reset();
            await _chatbotService.Initialize();

            return Ok();
        }

        [HttpGet]
        [Route("initialize")]
        public async Task<IActionResult> Initialize()
        {
            return Ok(await _chatbotService.Initialize());
        }

        [HttpGet]
        [Route("reset")]
        public async Task<IActionResult> Reset()
        {
            return Ok(await _chatbotService.Reset());
        }
    }
}
