using Chatbot.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IMessageService
    {
        Task<IList<Message>> GetAll();
        Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PaginationOptions options);
        Task<IList<Message>> GetByDateRange(DateTime startDate, DateTime endDate);
        Task<Api.DTO.Pagination.PaginationResult> GetByDateRangePaginated(DateTime startDate, DateTime endDate, Api.DTO.Pagination.PaginationOptions options);
        Task<Message> Save(Message message);
    }
}
