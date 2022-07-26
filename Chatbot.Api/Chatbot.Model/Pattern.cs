using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Model
{
    public class Pattern
    {
        public int Id { get; set; }

        [ForeignKey("Intent")]
        public int IntentId { get; set; }
        public string Text { get; set; }
    }
}
