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
