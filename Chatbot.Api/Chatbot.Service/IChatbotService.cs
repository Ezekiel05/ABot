using System.Net;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IChatbotService
    {
        Task<HttpStatusCode> Initialize();
        Task<HttpStatusCode> Reset();
    }
}
