using Chatbot.Migration.Helpers;
using Chatbot.Model;
using System.Data.Entity;

namespace Chatbot.Migration
{
    public class ChatbotDbContext : DbContext
    {
        private static readonly string _connectionString = ConnectionStrings.ChatbotDB;

        public ChatbotDbContext() : base(_connectionString) { }

        public virtual IDbSet<Message> Messages { get; set; }
    }
}
