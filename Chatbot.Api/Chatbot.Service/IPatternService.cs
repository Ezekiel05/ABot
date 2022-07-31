using Chatbot.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface IPatternService
    {
        Task<IList<Pattern>> GetAll();
        Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PaginationOptions options);
        Task<Pattern> Get(int patternId);
        Task<IList<Pattern>> GetByIntentId(int intentId);
        Task<Pattern> Save(Pattern patternToSave);
        Task<bool> Delete(int patternId);
    }
}
