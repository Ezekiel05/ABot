using Chatbot.Api.DTO.Pagination;
using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class FeedbackService : IFeedbackService
    {
        private readonly ChatbotDbContext _context;

        public FeedbackService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<Feedback>> GetAll()
        {
            return await _context.Feedbacks.ToListAsync();
        }

        public async Task<PaginationResult> GetAllPaginated(FeedbackOptions options)
        {
            IQueryable<Feedback> feedbacks = _context.Feedbacks;

            if (!string.IsNullOrEmpty(options.Search))
            {
                string search = options.Search.ToLower();
                feedbacks = feedbacks.Where(p => p.Comment.ToLower().Contains(search));
            }

            if (options.StartDate.HasValue && options.EndDate.HasValue)
            {
                IQueryable<Message> messages = _context.Messages;

                messages = messages.Where(m =>
                    m.MessageDate > options.StartDate.Value &&
                    m.MessageDate < options.EndDate.Value.AddDays(1).AddMilliseconds(-1)
                );

                feedbacks = feedbacks.Where(fb => messages.Select(m => m.SessionInfoId).Contains(fb.SessionId));
            }

            if (options.Scores != null && options.Scores.Any())
            {
                feedbacks = feedbacks.Where(p => options.Scores.Contains(p.Score));
            }

            return await PaginationResult(feedbacks, options);
        }

        private async Task<Api.DTO.Pagination.PaginationResult> PaginationResult(IQueryable<Feedback> feedbacks, Api.DTO.Pagination.PaginationOptions options)
        {
            int count = feedbacks.Count();

            string sortBy = options.SortBy.FirstOrDefault();
            bool sortDesc = options.SortDesc.FirstOrDefault();

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "id":
                        feedbacks = sortDesc ?
                            feedbacks.OrderByDescending(o => o.Id) :
                            feedbacks.OrderBy(o => o.Id);
                        break;

                    case "sessionId":
                        feedbacks = sortDesc ?
                            feedbacks.OrderByDescending(o => o.SessionId) :
                            feedbacks.OrderBy(o => o.SessionId);
                        break;

                    case "score":
                        feedbacks = sortDesc ?
                            feedbacks.OrderByDescending(o => o.Score) :
                            feedbacks.OrderBy(o => o.Score);
                        break;

                    case "comment":
                        feedbacks = sortDesc ?
                            feedbacks.OrderByDescending(o => o.Comment) :
                            feedbacks.OrderBy(o => o.Comment);
                        break;

                    default:
                        break;
                }
            }

            IList<Feedback> results = await feedbacks
                .Skip(count > options.ItemsPerPage ? (options.Page - 1) * options.ItemsPerPage : 0)
                .Take(options.ItemsPerPage)
                .ToListAsync();

            return new Api.DTO.Pagination.PaginationResult
            {
                Result = results,
                Total = count
            };
        }

        public async Task<Feedback> Get(int id)
        {
            return await _context.Feedbacks.FindAsync(id);
        }

        public async Task<Feedback> Save(Feedback feedback)
        {
            Feedback existingFeedback = await _context.Feedbacks.FindAsync(feedback.Id);

            if (existingFeedback == null)
            {
                _context.Feedbacks.Add(feedback);
            }
            else
            {
                existingFeedback.SessionId = feedback.SessionId;
                existingFeedback.Score = feedback.Score;
                existingFeedback.Comment = feedback.Comment;
            }

            await _context.SaveChangesAsync();

            return feedback;
        }

        public async Task<bool> Delete(int feedbackId)
        {
            Feedback feedbackToDelete = await _context.Feedbacks.FindAsync(feedbackId);

            if (feedbackToDelete == null)
            {
                return false;
            }
            else
            {
                _context.Feedbacks.Remove(feedbackToDelete);
            }

            int deletedEntry = await _context.SaveChangesAsync();

            return deletedEntry > 0;
        }
    }
}
