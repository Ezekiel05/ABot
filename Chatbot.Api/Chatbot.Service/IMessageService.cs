using Chatbot.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IMessageService
    {
        Task<IList<Message>> GetAll();
        Task<Api.DTO.Pagination.PaginationResult> GetPaginated(Api.DTO.Pagination.MessageOptions options);
        Task<IList<Message>> GetByDateRange(DateTime startDate, DateTime endDate);
        Task<Message> Save(Message message);
    }
}
