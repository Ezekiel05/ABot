using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IIntentAndResponseService
    {
        Task<IList<Api.DTO.Intent>> GetAll();
        Task<bool> BulkSave(IList<Api.DTO.Intent> intents);
    }
}
