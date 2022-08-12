using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class ResponseService : IResponseService
    {
        private readonly ChatbotDbContext _context;

        public ResponseService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<Response>> GetAll()
        {
            return await _context.Responses.ToListAsync();
        }

        public async Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.ResponseOptions options)
        {
            IQueryable<Response> responses = _context.Responses;

            if (options.IntentId.HasValue)
            {
                responses = responses.Where(p => p.IntentId == options.IntentId.Value);
            }

            return await PaginationResult(responses, options);
        }

        private async Task<Api.DTO.Pagination.PaginationResult> PaginationResult(IQueryable<Response> responses, Api.DTO.Pagination.ResponseOptions options)
        {
            int count = responses.Count();

            string sortBy = options.SortBy.FirstOrDefault();
            bool sortDesc = options.SortDesc.FirstOrDefault();

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "id":
                        responses = sortDesc ?
                            responses.OrderByDescending(o => o.Id) :
                            responses.OrderBy(o => o.Id);
                        break;

                    case "intentId":
                        responses = sortDesc ?
                            responses.OrderByDescending(o => o.IntentId) :
                            responses.OrderBy(o => o.IntentId);
                        break;

                    default:
                        break;
                }
            }

            IList<Api.DTO.ResponseCollection> results = await responses
                .Skip((options.Page - 1) * options.ItemsPerPage)
                .Take(options.ItemsPerPage)
                .Select(r => new Api.DTO.ResponseCollection
                {
                    Id = r.Id,
                    IntentId = r.IntentId,
                    IsQuestion = r.IsQuestion,
                    ContentCount = _context.ResponseContents.Count(c => c.ResponseId == r.Id)
                })
                .ToListAsync();

            return new Api.DTO.Pagination.PaginationResult
            {
                Result = results,
                Total = count
            };
        }

        public async Task<Response> Get(int responseId)
        {
            return await _context.Responses.FindAsync(responseId);
        }

        public async Task<IList<Response>> GetByIntentId(int intentId)
        {
            return await _context.Responses.Where(r => r.IntentId == intentId).ToListAsync();
        }

        public async Task<IList<ResponseContent>> GetAllContents()
        {
            return await _context.ResponseContents.ToListAsync();
        }

        public async Task<IList<ResponseContent>> GetContents(int responseId)
        {
            return await _context.ResponseContents.Where(r => r.ResponseId == responseId).ToListAsync();
        }

        public async Task<Api.DTO.Pagination.PaginationResult> GetAllContentsPaginated(Api.DTO.Pagination.ResponseContentOptions options)
        {
            IQueryable<ResponseContent> responseContents = _context.ResponseContents;

            string search = options.Search.ToLower();

            if (!string.IsNullOrEmpty(search))
            {
                responseContents = responseContents.Where(p => p.ResponseText.ToLower().Contains(search));
            }

            if (options.ResponseId.HasValue)
            {
                responseContents = responseContents.Where(p => p.ResponseId == options.ResponseId.Value);
            }

            return await ContentsPaginationResult(responseContents, options);
        }

        private async Task<Api.DTO.Pagination.PaginationResult> ContentsPaginationResult(IQueryable<ResponseContent> responseContents, Api.DTO.Pagination.ResponseContentOptions options)
        {
            int count = responseContents.Count();

            string sortBy = options.SortBy.FirstOrDefault();
            bool sortDesc = options.SortDesc.FirstOrDefault();

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "id":
                        responseContents = sortDesc ?
                            responseContents.OrderByDescending(o => o.Id) :
                            responseContents.OrderBy(o => o.Id);
                        break;

                    case "responseId":
                        responseContents = sortDesc ?
                            responseContents.OrderByDescending(o => o.ResponseId) :
                            responseContents.OrderBy(o => o.ResponseId);
                        break;

                    case "orderIndex":
                        responseContents = sortDesc ?
                            responseContents.OrderByDescending(o => o.OrderIndex) :
                            responseContents.OrderBy(o => o.OrderIndex);
                        break;

                    case "responseText":
                        responseContents = sortDesc ?
                            responseContents.OrderByDescending(o => o.ResponseText) :
                            responseContents.OrderBy(o => o.ResponseText);
                        break;

                    default:
                        break;
                }
            }

            IList<ResponseContent> results = await responseContents
                .Skip(count > options.ItemsPerPage ? (options.Page - 1) * options.ItemsPerPage : 0)
                .Take(options.ItemsPerPage)
                .ToListAsync();

            return new Api.DTO.Pagination.PaginationResult
            {
                Result = results,
                Total = count
            };
        }

        public async Task<Response> Save(Response responseToSave)
        {
            Response existingResponse = await _context.Responses.FindAsync(responseToSave.Id);

            if (existingResponse == null)
            {
                _context.Responses.Add(responseToSave);
            }
            else
            {
                existingResponse.IntentId = responseToSave.IntentId;
                existingResponse.IsQuestion = responseToSave.IsQuestion;
            }

            await _context.SaveChangesAsync();

            return responseToSave;
        }

        public async Task<ResponseContent> SaveContent(ResponseContent responseContentToSave)
        {
            ResponseContent existingResponseContent = await _context.ResponseContents.FindAsync(responseContentToSave.Id);

            if (existingResponseContent == null)
            {
                _context.ResponseContents.Add(responseContentToSave);
            }
            else
            {
                existingResponseContent.OrderIndex = responseContentToSave.OrderIndex;
                existingResponseContent.ResponseId = responseContentToSave.ResponseId;
                existingResponseContent.ResponseText = responseContentToSave.ResponseText;
            }

            await _context.SaveChangesAsync();

            return responseContentToSave;
        }

        public async Task<bool> Delete(int responseId)
        {
            Response responseToDelete = await _context.Responses.FindAsync(responseId);

            if (responseToDelete == null)
            {
                return false;
            }
            else
            {
                _context.Responses.Remove(responseToDelete);
            }

            int deletedEntry = await _context.SaveChangesAsync();

            return deletedEntry > 0;
        }

        public async Task<bool> DeleteContent(int responseContentId)
        {
            ResponseContent responseContentToDelete = await _context.ResponseContents.FindAsync(responseContentId);

            if (responseContentToDelete == null)
            {
                return false;
            }
            else
            {
                _context.ResponseContents.Remove(responseContentToDelete);
            }

            int deletedEntry = await _context.SaveChangesAsync();

            return deletedEntry > 0;
        }
    }
}
