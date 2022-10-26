using System;
using System.Collections.Generic;

namespace Chatbot.Api.DTO.Pagination
{
    public class FeedbackOptions : PaginationOptions
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public IList<int> Scores { get; set; }
    }
}
