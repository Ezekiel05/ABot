using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class SessionInfoController : BaseController
    {
        private readonly ISessionInfoService _sessionInfoService;

        public SessionInfoController
        (
            ISessionInfoService sessionInfoService
        )
        {
            _sessionInfoService = sessionInfoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IList<SessionInfo> result = await _sessionInfoService.GetAll();

            return Ok(result);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            SessionInfo result = await _sessionInfoService.Get(id);

            return Ok(result);
        }

        [HttpGet]
        [Route("generate")]
        public async Task<IActionResult> Generate()
        {
            SessionInfo result = await _sessionInfoService.Generate();

            return Ok(result);
        }

        [HttpGet]
        [Route("end")]
        public async Task<IActionResult> EndSession(Guid id)
        {
            bool result = await _sessionInfoService.EndSession(id);

            return Ok(result);
        }
    }
}
