using System.Collections.Generic;

namespace Chatbot.Api.DTO
{
    public class Intent : Model.Intent
    {
        public IList<string> Patterns { get; set; }
        public IList<IList<string>> Responses { get; set; }
    }
}
