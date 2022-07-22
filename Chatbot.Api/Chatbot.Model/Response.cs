using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Model
{
    public class Response
    {
        public int Id { get; set; }

        [ForeignKey("Intent")]
        public int IntentId { get; set; }
        public Intent Intent { get; set; }
        public string ResponseText { get; set; }
    }
}
