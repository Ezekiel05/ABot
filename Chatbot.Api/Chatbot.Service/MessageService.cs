using Chatbot.Migration;
using Chatbot.Model;
using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class MessageService : IMessageService
    {
        private readonly ChatbotDbContext _context;

        public MessageService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<Message>> GetAll()
        {
            return await _context.Messages.ToListAsync();
        }
    }
}
