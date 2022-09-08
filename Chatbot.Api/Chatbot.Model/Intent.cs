using System;
using System.Collections.Generic;

namespace Chatbot.Model
{
    public class Intent
    {
        public int Id { get; set; }
        public Guid Guid { get; set; }
        public string Tag { get; set; }
        public ICollection<Pattern> Patterns { get; set; }
        public ICollection<Response> Responses { get; set; }
    }
}
