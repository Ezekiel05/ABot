using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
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

        public async Task<Intent> Get(int intentId)
        {
            return await _context.Intents.FindAsync(intentId);
        }

        public async Task<bool> Save(Intent intentToSave)
        {
            Intent existingIntent = await _context.Intents.FindAsync(intentToSave.Id);

            if (existingIntent == null)
            {
                _context.Intents.Add(intentToSave);
            }
            else
            {
                existingIntent.Tag = intentToSave.Tag;
                existingIntent.Patterns = intentToSave.Patterns;
            }

            int savedEntry = await _context.SaveChangesAsync();

            return savedEntry > 0;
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
    }
}
