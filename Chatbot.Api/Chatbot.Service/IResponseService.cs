using Chatbot.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IResponseService
    {
        Task<IList<Response>> GetAll();
        Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PaginationOptions options);
        Task<Response> Get(int responseId);
        Task<IList<Response>> GetByIntentId(int intentId);
        Task<IList<ResponseContent>> GetAllContents();
        Task<IList<ResponseContent>> GetContents(int responseId);
        Task<Response> Save(Response responseToSave);
        Task<ResponseContent> SaveContent(ResponseContent responseContentToSave);
        Task<bool> Delete(int responseId);
        Task<bool> DeleteContent(int responseContentId);
    }
}
