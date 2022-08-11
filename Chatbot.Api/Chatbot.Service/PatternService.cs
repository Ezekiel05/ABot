using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class PatternService : IPatternService
    {
        private readonly ChatbotDbContext _context;

        public PatternService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<Pattern>> GetAll()
        {
            return await _context.Patterns.ToListAsync();
        }

        public async Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PatternOptions options)
        {
            IQueryable<Pattern> patterns = _context.Patterns;

            string search = options.Search.ToLower();

            if (!string.IsNullOrEmpty(search))
            {
                patterns = patterns.Where(p => p.Text.ToLower().Contains(search));
            }

            if (options.IntentId.HasValue)
            {
                patterns = patterns.Where(p => p.IntentId == options.IntentId.Value);
            }

            return await PaginationResult(patterns, options);
        }

        private async Task<Api.DTO.Pagination.PaginationResult> PaginationResult(IQueryable<Pattern> patterns, Api.DTO.Pagination.PatternOptions options)
        {
            int count = patterns.Count();

            string sortBy = options.SortBy.FirstOrDefault();
            bool sortDesc = options.SortDesc.FirstOrDefault();

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "id":
                        patterns = sortDesc ?
                            patterns.OrderByDescending(o => o.Id) :
                            patterns.OrderBy(o => o.Id);
                        break;

                    case "intentId":
                        patterns = sortDesc ?
                            patterns.OrderByDescending(o => o.IntentId) :
                            patterns.OrderBy(o => o.IntentId);
                        break;

                    case "text":
                        patterns = sortDesc ?
                            patterns.OrderByDescending(o => o.Text) :
                            patterns.OrderBy(o => o.Text);
                        break;

                    default:
                        break;
                }
            }

            IList<Pattern> results = await patterns
                .Skip(count > options.ItemsPerPage ? (options.Page - 1) * options.ItemsPerPage : 0)
                .Take(options.ItemsPerPage)
                .ToListAsync();

            return new Api.DTO.Pagination.PaginationResult
            {
                Result = results,
                Total = count
            };
        }

        public async Task<Pattern> Get(int patternId)
        {
            return await _context.Patterns.FindAsync(patternId);
        }

        public async Task<IList<Pattern>> GetByIntentId(int intentId)
        {
            return await _context.Patterns.Where(pattern => pattern.IntentId == intentId).ToListAsync();
        }

        public async Task<Pattern> Save(Pattern patternToSave)
        {
            Pattern existingPattern = await _context.Patterns.FindAsync(patternToSave.Id);

            if (existingPattern == null)
            {
                _context.Patterns.Add(patternToSave);
            }
            else
            {
                existingPattern.IntentId = patternToSave.IntentId;
                existingPattern.Text = patternToSave.Text;
            }

            await _context.SaveChangesAsync();

            return patternToSave;
        }

        public async Task<bool> Delete(int patternId)
        {
            Pattern patternToDelete = await _context.Patterns.FindAsync(patternId);

            if (patternToDelete == null)
            {
                return false;
            }
            else
            {
                _context.Patterns.Remove(patternToDelete);
            }

            int deletedEntry = await _context.SaveChangesAsync();

            return deletedEntry > 0;
        }
    }
}
