using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class IntentController : BaseController
    {
        private readonly IIntentService _intentService;

        public IntentController
        (
            IIntentService intentService
        )
        {
            _intentService = intentService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            IList<Intent> intents = await _intentService.GetAll();

            return Ok(intents);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Intent intent = await _intentService.Get(id);

            return Ok(intent);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Intent intent)
        {
            int savedEntryId = await _intentService.Save(intent);

            return Ok(savedEntryId);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _intentService.Delete(id);

            return Ok(isDeleted);
        }
    }
}
