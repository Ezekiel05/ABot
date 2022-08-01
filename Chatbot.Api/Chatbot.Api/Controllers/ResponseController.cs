using Chatbot.Model;
using Chatbot.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class ResponseController : BaseController
    {
        private readonly IResponseService _responseService;

        public ResponseController
        (
            IResponseService responseService
        )
        {
            _responseService = responseService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            IList<Response> responses = await _responseService.GetAll();

            return Ok(responses);
        }

        [HttpPost]
        [Route("paginated")]
        public async Task<IActionResult> GetAllPaginated([FromBody] DTO.Pagination.ResponseOptions options)
        {
            DTO.Pagination.PaginationResult result = await _responseService.GetAllPaginated(options);

            return Ok(result);
        }

        [HttpGet]
        [Route("content")]
        public async Task<IActionResult> GetContents()
        {
            IList<ResponseContent> responseContents = await _responseService.GetAllContents();

            return Ok(responseContents);
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            Response response = await _responseService.Get(id);

            return Ok(response);
        }

        [HttpGet]
        [Route("content/{id}")]
        public async Task<IActionResult> GetContents(int id)
        {
            IList<ResponseContent> responseContents = await _responseService.GetContents(id);

            return Ok(responseContents);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Response response)
        {
            Response savedEntry = await _responseService.Save(response);

            return Ok(savedEntry);
        }

        [HttpPost]
        [Route("content")]
        public async Task<IActionResult> Post([FromBody] ResponseContent responseContent)
        {
            ResponseContent savedEntry = await _responseService.SaveContent(responseContent);

            return Ok(savedEntry);
        }

        [HttpPost]
        [Route("content/paginated")]
        public async Task<IActionResult> GetAllContentsPaginated([FromBody] DTO.Pagination.ResponseContentOptions options)
        {
            DTO.Pagination.PaginationResult result = await _responseService.GetAllContentsPaginated(options);

            return Ok(result);
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await _responseService.Delete(id);

            return Ok(isDeleted);
        }

        [HttpDelete]
        [Route("content/{responseContentId}")]
        public async Task<IActionResult> DeleteContent(int responseContentId)
        {
            bool isDeleted = await _responseService.DeleteContent(responseContentId);

            return Ok(isDeleted);
        }
    }
}
