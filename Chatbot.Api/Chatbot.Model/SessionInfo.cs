using System;
using System.ComponentModel.DataAnnotations;

namespace Chatbot.Model
{
    public class SessionInfo
    {
        [Key]
        public Guid SessionId { get; set; }
        public DateTime Date { get; set; }
        public DateTime Expiration { get; set; }
    }
}
