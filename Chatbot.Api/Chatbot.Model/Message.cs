using System;
using System.ComponentModel.DataAnnotations;

namespace Chatbot.Model
{
    public class Message
    {
        [Key]
        public int Id { get; set; }
        public string StudentId { get; set; }
        public string ChatMessage { get; set; }
        public bool IsBot { get; set; }
        public DateTime MessageDate { get; set; }
    }
}
