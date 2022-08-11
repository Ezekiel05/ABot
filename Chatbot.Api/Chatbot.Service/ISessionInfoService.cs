using Chatbot.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public interface ISessionInfoService
    {
        Task<IList<SessionInfo>> GetAll();
        Task<SessionInfo> Get(Guid id);
        Task<SessionInfo> Generate();
        Task<bool> EndSession(Guid id);
    }
}
