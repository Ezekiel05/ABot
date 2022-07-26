using Chatbot.Api.DTO;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class IntentAndResponseController : BaseController
    {
        private readonly IIntentAndResponseService _intentAndResponseService;

        public IntentAndResponseController
        (
            IIntentAndResponseService intentAndResponseService
        )
        {
            _intentAndResponseService = intentAndResponseService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            IList<Intent> intents = await _intentAndResponseService.GetAll();

            return Ok(intents);
        }
    }
}
