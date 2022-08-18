using Chatbot.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IFeedbackService
    {
        Task<IList<Feedback>> GetAll();
        Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PaginationOptions options);
        Task<Feedback> Get(int id);
        Task<Feedback> Save(Feedback feedback);
        Task<bool> Delete(int intentId);
    }
}
