using System;

namespace Chatbot.Api.DTO.Pagination
{
    public class MessageOptions : PaginationOptions
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? ShowBotMessages { get; set; }
    }
}
