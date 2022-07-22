using Chatbot.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IResponseService
    {
        Task<IList<Response>> GetAll();
        Task<Response> Get(int responseId);
        Task<IList<Response>> GetByIntentId(int intentId);
        Task<bool> Save(Response responseToSave);
        Task<bool> Delete(int responseId);
    }
}
