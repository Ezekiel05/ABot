using Chatbot.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IMessageService
    {
        Task<IList<Message>> GetAll();
        Task<bool> Save(Message message);
    }
}
