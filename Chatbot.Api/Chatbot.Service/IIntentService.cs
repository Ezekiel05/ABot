using Chatbot.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IIntentService
    {
        Task<IList<Intent>> GetAll();
        Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PaginationOptions options);
        Task<Intent> Get(int intentId);
        Task<Intent> Get(Guid intentGuid);
        Task<Intent> Save(Intent intentToSave);
        Task<bool> Delete(int intentId);
        Task<bool> Delete(Guid intentGuid);
    }
}
