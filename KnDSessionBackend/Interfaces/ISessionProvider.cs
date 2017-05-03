using KodeNamesBackend.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KodeNamesBackend.Interfaces
{
    public interface ISessionProvider
    {
        string GetNewSessionId();
        GameSession CreateSession(GameBoard board);
        GameSession GetSession(string sessionId);
        void DestroyOldSessions();
        GameSession PerformMove(string sessionId, GameBoard board);
    }
}
