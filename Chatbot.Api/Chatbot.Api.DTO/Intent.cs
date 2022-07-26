using System.Collections.Generic;

namespace Chatbot.Api.DTO
{
    public class Intent
    {
        public string Tag { get; set; }
        public List<string> Patterns { get; set; }
        public List<List<string>> Responses { get; set; }
    }
}
