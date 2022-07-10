using System.Collections.Generic;

namespace Chatbot.Model
{
    public class Intent
    {
        public int Id { get; set; }
        public string Tag { get; set; }
        public string Patterns { get; set; }
        public IList<Response> Responses { get; set; }
    }

    public class Response
    {
        public int Id { get; set; }
        public string ResponseText { get; set; }
    }
}
