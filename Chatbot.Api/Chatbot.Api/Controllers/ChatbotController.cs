using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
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

        [HttpPost]
        [Route("message")]
        public async Task<IActionResult> Message([FromBody] DTO.MessageContent message)
        {
            string messageToPython = message.ChatMessage;

            if (message.IsPreviousMessageAQuestion)
            {
                messageToPython = string.Format("{0}: {1}", message.IntentTag, message.ChatMessage);
            }

            if (message.EndOfQuestions)
            {
                messageToPython = $"Yes:{message.YesAnswerCount} {messageToPython}";
            }

            return Ok(await _chatbotService.Message(messageToPython));
        }
    }
}
