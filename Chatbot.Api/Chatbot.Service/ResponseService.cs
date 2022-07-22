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

        public async Task<Response> Get(int responseId)
        {
            return await _context.Responses.FindAsync(responseId);
        }

        public async Task<IList<Response>> GetByIntentId(int intentId)
        {
            return await _context.Responses.Where(r => r.IntentId == intentId).ToListAsync();
        }

        public async Task<bool> Save(Response responseToSave)
        {
            Response existingResponse = await _context.Responses.FindAsync(responseToSave.Id);

            if (existingResponse == null)
            {
                _context.Responses.Add(responseToSave);
            }
            else
            {
                existingResponse.IntentId = responseToSave.IntentId;
                existingResponse.ResponseText = responseToSave.ResponseText;
            }

            int savedEntry = await _context.SaveChangesAsync();

            return savedEntry > 0;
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
    }
}
