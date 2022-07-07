using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public async Task<bool> Save(Message message)
        {
            message.MessageDate = DateTime.Now;
            _context.Messages.Add(message);

            return (await _context.SaveChangesAsync()) > 0;
        }
    }
}
