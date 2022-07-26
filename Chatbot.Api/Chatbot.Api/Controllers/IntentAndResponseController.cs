using Chatbot.Api.DTO;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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

            return Ok(new { intents });
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] JObject jsonToSave)
        {
            string jsonString = jsonToSave["intents"].ToString();

            IList<Intent> intents = JsonConvert.DeserializeObject<IList<Intent>>(jsonString);

            bool isSaved = await _intentAndResponseService.BulkSave(intents);

            return Ok(isSaved);
        }
    }
}
