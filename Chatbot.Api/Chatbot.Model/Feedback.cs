using System;

namespace Chatbot.Model
{
    public class Feedback
    {
        public int Id { get; set; }
        public Guid SessionId { get; set; }
        public int Score { get; set; }
        public string Comment { get; set; }
    }
}
