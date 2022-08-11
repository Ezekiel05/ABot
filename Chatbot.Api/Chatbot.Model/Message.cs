using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Model
{
    public class Message
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("SessionInfo")]
        public Guid? SessionInfoId { get; set; }
        public string ChatMessage { get; set; }
        public bool IsBot { get; set; }
        public DateTime MessageDate { get; set; }
    }
}
