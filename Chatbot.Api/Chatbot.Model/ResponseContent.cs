using System.ComponentModel.DataAnnotations.Schema;

namespace Chatbot.Model
{
    public class ResponseContent
    {
        public int Id { get; set; }

        [ForeignKey("Response")]
        public int ResponseId { get; set; }
        public int OrderIndex { get; set; }
        public string ResponseText { get; set; }
        public bool IsQuestion { get; set; }
    }
}
