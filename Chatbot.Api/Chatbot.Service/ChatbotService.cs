using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class ChatbotService : IChatbotService
    {
        public IConfiguration Configuration { get; }

        private readonly string chatbotInitialize;
        private readonly string chatbotReset;
        private readonly string chatbotMessage;

        public ChatbotService
        (
            IConfiguration configuration
        )
        {
            Configuration = configuration;

            chatbotInitialize = Configuration.GetSection("ChatbotPython:Initialize").Value ?? "https://pythonclusters-84676-0.cloudclusters.net/chatbot/";
            chatbotReset = Configuration.GetSection("ChatbotPython:Reset").Value ?? "https://pythonclusters-84676-0.cloudclusters.net/chatbot/reset";
            chatbotMessage = Configuration.GetSection("ChatbotPython:Message").Value ?? "https://pythonclusters-84676-0.cloudclusters.net/endpoint";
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

        public async Task<object> Message(string message)
        {
            string result = default;
            string url = string.Format("{0}?message={1}", chatbotMessage, message);
            var request = (HttpWebRequest)WebRequest.Create(url);
            using var response = await request.GetResponseAsync() as HttpWebResponse;
            if (response != null)
            {
                Stream dataStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(dataStream);
                string responseFromServer = reader.ReadToEnd();
                result = responseFromServer;

                reader.Close();
                dataStream.Close();
                response.Close();
            }

            return JObject.Parse(result);
        }
    }
}
