using Chatbot.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IMessageService
    {
        Task<IList<Message>> GetAll();
        Task<IList<Message>> GetByDateRange(DateTime startDate, DateTime endDate);
        Task<Message> Save(Message message);
    }
}
