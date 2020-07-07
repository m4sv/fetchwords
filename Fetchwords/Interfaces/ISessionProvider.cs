using Fetchwords.Models;
using System.Collections.Generic;

namespace Fetchwords.Interfaces
{
    public interface ISessionProvider
    {
        /// <summary>
        /// Gets a new 6 character session Id string
        /// </summary>
        /// <returns></returns>
        string GetNewSessionId();
        
        /// <summary>
        /// Creates a new session in the static list using the provided gameboard.
        /// Returns the id of the new session inside the GameSession object.
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        GameSession CreateSession(GameBoard board);
        
        /// <summary>
        /// Retrieves the GameSession from the static list identified by the sessionId.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        GameSession GetSession(string sessionId);
        
        /// <summary>
        /// Removes all expired sessions from the static session list.
        /// </summary>
        void DestroyOldSessions();
        
        /// <summary>
        /// Updates the GameBoard's revealed card list specified by session Id.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="revealedCards"></param>
        /// <returns></returns>
        GameSession PerformMove(string sessionId, List<int> revealedCards);
        
        /// <summary>
        /// Updates the specified sessions gameboard to use a new seed.
        /// Resets revealed card list.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="newBoardSeed"></param>
        /// <returns></returns>
        GameSession UpdateSeed(string sessionId, string newBoardSeed);

        /// <summary>
        /// Increments the numberOfSpymasters count for the session specified by Id.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        GameSession AddSpyMaster(string sessionId);

        /// <summary>
        /// Adds the provided spy master hint to the hint list.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="teamColor"></param>
        /// <param name="hintText"></param>
        /// <param name="hintNumber"></param>
        /// <returns></returns>
        GameSession AddSpyMasterHint(string sessionId, string teamColor, string hintText, int hintNumber);

        /// <summary>
        /// Adds a text value to the session log.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="logText"></param>
        void LogMove(string sessionId, string logText);

        /// <summary>
        /// Removes all logged entries from the session log.
        /// </summary>
        /// <param name="sessionId"></param>
        void ClearLog(string sessionId);
    }
}
