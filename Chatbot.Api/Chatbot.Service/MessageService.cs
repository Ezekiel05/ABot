using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class MessageService : IMessageService
    {
        private readonly ChatbotDbContext _context;

        public MessageService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<Message>> GetAll()
        {
            return await _context.Messages.ToListAsync();
        }

        public async Task<Api.DTO.Pagination.PaginationResult> GetPaginated(Api.DTO.Pagination.MessageOptions options)
        {
            IQueryable<Message> messages = _context.Messages;

            if (options.StartDate.HasValue && options.EndDate.HasValue)
            {
                messages = messages.Where(m =>
                    m.MessageDate > options.StartDate.Value &&
                    m.MessageDate < options.EndDate.Value.AddDays(1).AddMilliseconds(-1)
                );
            }

            if (options.ShowBotMessages.HasValue)
            {
                messages = messages.Where(m => m.IsBot == options.ShowBotMessages.Value);
            }

            return await PaginationResult(messages, options);
        }

        public async Task<IList<Message>> GetByDateRange(DateTime startDate, DateTime endDate)
        {
            return await _context.Messages.Where(m => m.MessageDate > startDate && m.MessageDate < endDate).ToListAsync();
        }

        private async Task<Api.DTO.Pagination.PaginationResult> PaginationResult(IQueryable<Message> messages, Api.DTO.Pagination.MessageOptions options)
        {
            int count = messages.Count();

            string sortBy = options.SortBy.FirstOrDefault();
            bool sortDesc = options.SortDesc.FirstOrDefault();

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "id":
                        messages = sortDesc ?
                            messages.OrderByDescending(o => o.Id) :
                            messages.OrderBy(o => o.Id);
                        break;

                    case "sessionInfoId":
                        messages = sortDesc ?
                            messages.OrderByDescending(o => o.SessionInfoId) :
                            messages.OrderBy(o => o.SessionInfoId);
                        break;

                    case "chatMessage":
                        messages = sortDesc ?
                            messages.OrderByDescending(o => o.ChatMessage) :
                            messages.OrderBy(o => o.ChatMessage);
                        break;

                    case "isBot":
                        messages = sortDesc ?
                            messages.OrderByDescending(o => o.IsBot) :
                            messages.OrderBy(o => o.IsBot);
                        break;

                    case "messageDateString":
                        messages = sortDesc ?
                            messages.OrderByDescending(o => o.MessageDate) :
                            messages.OrderBy(o => o.MessageDate);
                        break;

                    default:
                        break;
                }
            }

            IList<Api.DTO.Message> results = await messages
                .Skip(count > options.ItemsPerPage ? (options.Page - 1) * options.ItemsPerPage : 0)
                .Take(options.ItemsPerPage)
                .Select(message => new Api.DTO.Message
                {
                    Id = message.Id,
                    SessionInfoId = message.SessionInfoId,
                    ChatMessage = message.ChatMessage,
                    IsBot = message.IsBot,
                    MessageDate = message.MessageDate
                })
                .ToListAsync();

            return new Api.DTO.Pagination.PaginationResult
            {
                Result = results,
                Total = count
            };
        }

        public async Task<Message> Save(Message message)
        {
            message.MessageDate = DateTime.Now;
            _context.Messages.Add(message);

            await _context.SaveChangesAsync();

            return message;
        }
    }
}
