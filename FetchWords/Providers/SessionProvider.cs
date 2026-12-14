using FetchWords.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using FetchWords.Models;

namespace FetchWords.Providers
{
    /// <summary>
    /// In-memory session store. Registered as a singleton, so every request shares one instance;
    /// all access to the session list goes through <see cref="_sessionsLock"/> because requests run concurrently.
    /// </summary>
    public class SessionProvider: ISessionProvider
    {
        private const string AcceptableChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        private readonly List<GameSession> _sessions = new List<GameSession>();
        private readonly object _sessionsLock = new object();
        private readonly TimeSpan _sessionTimeout;

        /// <param name="sessionTimeoutSeconds">How long a session survives without a move (appsettings.json "sessionTimeout").</param>
        public SessionProvider(int sessionTimeoutSeconds)
        {
            if (sessionTimeoutSeconds <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(sessionTimeoutSeconds), sessionTimeoutSeconds,
                    "sessionTimeout must be set to a positive number of seconds in appsettings.json.");
            }
            _sessionTimeout = TimeSpan.FromSeconds(sessionTimeoutSeconds);
        }

        public GameSession GetSession(string sessionId)
        {
            lock (_sessionsLock)
            {
                return _sessions.FirstOrDefault(u => u.sessionId == sessionId);
            }
        }

        public GameSession CreateSession(GameBoard board)
        {
            var result = new GameSession();
            lock (_sessionsLock)
            {
                var newSessionId = GetNewSessionId();
                if(GetSession(newSessionId) == null)
                {
                    result.sessionId = newSessionId;
                }
                else
                {
                    //more than one collision is impressively unlikely
                    result.sessionId = GetNewSessionId();
                }
                result.sessionBoard = board;

                _sessions.Add(result);
            }
            return result;
        }

        public GameSession PerformMove(string sessionId, List<int> revealedCards)
        {
            lock (_sessionsLock)
            {
                var session = GetSession(sessionId);
                if (session != null)
                {
                    session.sessionBoard.revealedCards = revealedCards;
                    session.lastMoveTime = DateTime.UtcNow;
                }
                return session;
            }
        }

        public GameSession UpdateSeed(string sessionId, string newBoardSeed)
        {
            lock (_sessionsLock)
            {
                var session = GetSession(sessionId);
                if(session != null)
                {
                    session.sessionBoard.revealedCards = new List<int>();
                    session.sessionBoard.boardSeed = newBoardSeed;
                    session.lastMoveTime = DateTime.UtcNow;
                }
                return session;
            }
        }

        public void DestroyOldSessions()
        {
            lock (_sessionsLock)
            {
                _sessions.RemoveAll(u => u.lastMoveTime.Add(_sessionTimeout) < DateTime.UtcNow);
            }
        }

        public string GetNewSessionId()
        {
            return new string(Enumerable.Repeat(AcceptableChars, 6).Select(u => u[Random.Shared.Next(u.Length)]).ToArray());
        }
    }
}
