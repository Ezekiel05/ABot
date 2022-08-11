using Chatbot.DatabaseMigration;
using Chatbot.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class SessionInfoService : ISessionInfoService
    {
        private readonly ChatbotDbContext _context;
        private readonly int sessionExpirationHours = 24;

        public SessionInfoService
        (
            ChatbotDbContext context
        )
        {
            _context = context;
        }

        public async Task<IList<SessionInfo>> GetAll()
        {
            return await _context.SessionInfos.ToListAsync();
        }

        public async Task<SessionInfo> Get(Guid id)
        {
            return await _context.SessionInfos.FindAsync(id);
        }

        public async Task<SessionInfo> Generate()
        {
            SessionInfo generatedSession = new SessionInfo
            {
                SessionId = Guid.NewGuid(),
                Date = new DateTime()
            };

            generatedSession.Expiration = generatedSession.Date.AddDays(sessionExpirationHours);

            _context.SessionInfos.Add(generatedSession);

            int saveRowCount = await _context.SaveChangesAsync();

            if (saveRowCount <= 0)
            {
                return null;
            }

            return generatedSession;
        }
    }
}
