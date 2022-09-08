using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System;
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

        [HttpPost]
        [Route("paginated")]
        public async Task<IActionResult> GetAllPaginated([FromBody] DTO.Pagination.PaginationOptions options)
        {
            DTO.Pagination.PaginationResult intents = await _intentService.GetAllPaginated(options);

            return Ok(intents);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Intent intent = await _intentService.Get(id);

            return Ok(intent);
        }

        [HttpGet]
        [Route("key/{guid}")]
        public async Task<IActionResult> GetByGuid(Guid guid)
        {
            Intent intent = await _intentService.Get(guid);

            return Ok(intent);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Intent intent)
        {
            Intent savedEntry = await _intentService.Save(intent);

            return Ok(savedEntry);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _intentService.Delete(id);

            return Ok(isDeleted);
        }

        [HttpDelete]
        [Route("key/{guid}")]
        public async Task<IActionResult> DeleteByGuid(Guid guid)
        {
            bool isDeleted = await _intentService.Delete(guid);

            return Ok(isDeleted);
        }
    }
}
