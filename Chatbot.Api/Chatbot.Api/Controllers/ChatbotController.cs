using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Threading.Tasks;

namespace Chatbot.Api.Controllers
{
    public class ChatbotController : BaseController
    {
        public IConfiguration Configuration { get; }

        private readonly string chatbotInitialize;
        private readonly string chatbotReset;

        public ChatbotController
        (
            IConfiguration configuration
        )
        {
            Configuration = configuration;

            chatbotInitialize = Configuration.GetSection("ChatbotPython:Initialize").Value;
            chatbotReset = Configuration.GetSection("ChatbotPython:Reset").Value;
        }

        [HttpGet]
        [Route("restart")]
        public async Task<IActionResult> Restart()
        {
            await Reset();
            await Initialize();

            return Ok();
        }

        [HttpGet]
        [Route("initialize")]
        public async Task<IActionResult> Initialize()
        {
            HttpStatusCode result = default;
            var request = (HttpWebRequest)WebRequest.Create(chatbotInitialize);
            using var response = await request.GetResponseAsync() as HttpWebResponse;
            if (response != null)
            {
                result = response.StatusCode;
                response.Close();
            }

            return Ok(result);
        }

        [HttpGet]
        [Route("reset")]
        public async Task<IActionResult> Reset()
        {
            HttpStatusCode result = default;
            var request = (HttpWebRequest)WebRequest.Create(chatbotReset);

            try
            {
                using var response = await request.GetResponseAsync() as HttpWebResponse;
                if (response != null)
                {
                    result = response.StatusCode;
                    response.Close();
                }
            }
            catch
            {
                result = HttpStatusCode.OK;
            }

            return Ok(result);
        }
    }
}
