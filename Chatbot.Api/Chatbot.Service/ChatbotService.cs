using Microsoft.Extensions.Configuration;
using System.Net;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class ChatbotService : IChatbotService
    {
        public IConfiguration Configuration { get; }

        private readonly string chatbotInitialize;
        private readonly string chatbotReset;

        public ChatbotService
        (
            IConfiguration configuration
        )
        {
            Configuration = configuration;

            chatbotInitialize = Configuration.GetSection("ChatbotPython:Initialize").Value;
            chatbotReset = Configuration.GetSection("ChatbotPython:Reset").Value;
        }

        public async Task<HttpStatusCode> Initialize()
        {
            HttpStatusCode result = default;
            var request = (HttpWebRequest)WebRequest.Create(chatbotInitialize);
            using var response = await request.GetResponseAsync() as HttpWebResponse;
            if (response != null)
            {
                result = response.StatusCode;
                response.Close();
            }

            return result;
        }

        public async Task<HttpStatusCode> Reset()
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

            return result;
        }
    }
}
