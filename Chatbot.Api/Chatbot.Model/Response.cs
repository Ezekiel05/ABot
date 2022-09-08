using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Model
{
    public class Response
    {
        public int Id { get; set; }

        [ForeignKey("Intent")]
        public int IntentId { get; set; }
        public bool IsQuestion { get; set; }
        public ICollection<ResponseContent> ResponseContents { get; set; }
    }
}
