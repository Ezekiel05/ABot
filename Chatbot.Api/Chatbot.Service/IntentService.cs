using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class IntentService : IIntentService
    {
        private readonly ChatbotDbContext _context;

        public IntentService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<Intent>> GetAll()
        {
            return await _context.Intents.ToListAsync();
        }

        public async Task<Api.DTO.Pagination.PaginationResult> GetAllPaginated(Api.DTO.Pagination.PaginationOptions options)
        {
            IQueryable<Intent> intents = _context.Intents;

            string search = options.Search.ToLower();

            if (!string.IsNullOrEmpty(search))
            {
                intents = intents.Where(p => p.Tag.ToLower().Contains(search));
            }

            return await PaginationResult(intents, options);
        }

        private async Task<Api.DTO.Pagination.PaginationResult> PaginationResult(IQueryable<Intent> intents, Api.DTO.Pagination.PaginationOptions options)
        {
            int count = intents.Count();

            string sortBy = options.SortBy.FirstOrDefault();
            bool sortDesc = options.SortDesc.FirstOrDefault();

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "id":
                        intents = sortDesc ?
                            intents.OrderByDescending(o => o.Id) :
                            intents.OrderBy(o => o.Id);
                        break;

                    case "tag":
                        intents = sortDesc ?
                            intents.OrderByDescending(o => o.Tag) :
                            intents.OrderBy(o => o.Tag);
                        break;

                    default:
                        break;
                }
            }

            IList<Intent> results = await intents
                .Skip(count > options.ItemsPerPage ? (options.Page - 1) * options.ItemsPerPage : 0)
                .Take(options.ItemsPerPage)
                .ToListAsync();

            return new Api.DTO.Pagination.PaginationResult
            {
                Result = results,
                Total = count
            };
        }

        public async Task<Intent> Get(int intentId)
        {
            return await _context.Intents.FindAsync(intentId);
        }

        public async Task<Intent> Get(Guid intentGuid)
        {
            return await _context.Intents.FirstOrDefaultAsync(intent => intent.Guid == intentGuid);
        }

        public async Task<Intent> Save(Intent intentToSave)
        {
            Intent existingIntent = await _context.Intents.FindAsync(intentToSave.Id);

            if (existingIntent == null)
            {
                intentToSave.Guid = Guid.NewGuid();
                _context.Intents.Add(intentToSave);
            }
            else
            {
                existingIntent.Tag = intentToSave.Tag;
            }

            await _context.SaveChangesAsync();

            return intentToSave;
        }

        public async Task<bool> Delete(int intentId)
        {
            Intent intentToDelete = await _context.Intents.FindAsync(intentId);

            if (intentToDelete == null)
            {
                return false;
            }
            else
            {
                _context.Intents.Remove(intentToDelete);
            }

            int deletedEntry = await _context.SaveChangesAsync();

            return deletedEntry > 0;
        }

        public async Task<bool> Delete(Guid intentGuid)
        {
            Intent intentToDelete = await _context.Intents.FirstOrDefaultAsync(i => i.Guid == intentGuid);

            if (intentToDelete == null)
            {
                return false;
            }
            else
            {
                _context.Intents.Remove(intentToDelete);
            }

            int deletedEntry = await _context.SaveChangesAsync();

            return deletedEntry > 0;
        }
    }
}
