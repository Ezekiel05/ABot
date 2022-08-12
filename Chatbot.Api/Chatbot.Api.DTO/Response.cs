using System.Collections.Generic;

namespace Chatbot.Api.DTO
{
    public class Response
    {
        public bool IsQuestion { get; set; }
        public IList<string> Responses { get; set; }
    }
}
