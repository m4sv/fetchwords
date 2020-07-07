using System;
using System.Collections.Generic;

namespace Fetchwords.Models
{
    public class GameSession
    {
        public GameSession()
        {
            sessionBoard = new GameBoard();
            spyMasterHints = new List<SpyMasterHint>();
            sessionLog = new List<string>();
            lastMoveTime = DateTime.UtcNow;
        }

        public GameSession(GameSession copy)
        {
            sessionBoard = new GameBoard(copy.sessionBoard);
            lastMoveTime = copy.lastMoveTime;
            sessionId = copy.sessionId;
            numberOfPlayers = copy.numberOfPlayers;
            numberOfSpyMasters = copy.numberOfSpyMasters;
            spyMasterHints = copy.spyMasterHints;
            sessionLog = copy.sessionLog;
        }

        public int numberOfPlayers { get; set; }
        public int numberOfSpyMasters { get; set; }
        public string       sessionId       { get; set; }
        public GameBoard    sessionBoard    { get; set; }
        public DateTime     lastMoveTime    { get; set; }
        public List<SpyMasterHint> spyMasterHints { get; set; }
        public List<string> sessionLog { get; set; }
    }
}