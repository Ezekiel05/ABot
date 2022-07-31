using System.Collections.Generic;

namespace Chatbot.Api.DTO.Pagination
{
    public class PaginationOptions
    {
        public IList<string> SortBy { get; set; }
        public IList<bool> SortDesc { get; set; }
        public int Page { get; set; }
        public int ItemsPerPage { get; set; }
        public string Search { get; set; }
    }
}
