using Chatbot.Model;
using Microsoft.EntityFrameworkCore;

namespace Chatbot.DatabaseMigration
{
    public class ChatbotDbContext : DbContext
    {
        public ChatbotDbContext(DbContextOptions<ChatbotDbContext> options) : base(options) { }

        public virtual DbSet<Message> Messages { get; set; }
        public virtual DbSet<Intent> Intents { get; set; }
        public virtual DbSet<Response> Responses { get; set; }
    }
}
