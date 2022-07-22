using Chatbot.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IIntentService
    {
        Task<IList<Intent>> GetAll();
        Task<Intent> Get(int intentId);
        Task<bool> Save(Intent intentToSave);
        Task<bool> Delete(int intentId);
    }
}
