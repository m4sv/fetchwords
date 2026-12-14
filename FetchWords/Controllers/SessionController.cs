using Microsoft.AspNetCore.Mvc;
using FetchWords.Models;
using FetchWords.Interfaces;

namespace FetchWords.Controllers
{
    // Routes match the old Web API convention route (api/{controller}/{action}) that the frontend calls.
    // Not an [ApiController]: the frontend posts jQuery form data ($.post), not JSON, so bodies bind with
    // [FromForm], and binding stays lenient like Web API 2 (no automatic 400 responses).
    // Without [ApiController], ApiExplorer hides the actions unless opted in, which would leave the OpenAPI doc empty.
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(IgnoreApi = false)]
    public class SessionController : ControllerBase
    {
        readonly ISessionProvider _context;
        public SessionController(ISessionProvider context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates a new session using the provided the GameBoard.
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult<DataResponse<GameSession>> CreateSession([FromForm] GameBoard board)
        {
            _context.DestroyOldSessions();
            return new DataResponse<GameSession>()
            {
                data = _context.CreateSession(board)
            };
        }

        /// <summary>
        /// Retrieves an unexpired session when provided the session Id.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        [HttpGet]
        public ActionResult<DataResponse<GameSession>> GetSession([FromQuery] string sessionId)
        {
            _context.DestroyOldSessions();
            return new DataResponse<GameSession>()
            {
                data = _context.GetSession(sessionId)
            };
        }
        /// <summary>
        /// Updates the revealed cards of the specified session.
        /// </summary>
        /// <param name="move">Contains sessionId as well as the list of the index of all revealed cards.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult<DataResponse<GameSession>> PerformMove([FromForm] PerformMoveParameters move)
        {
            return new DataResponse<GameSession>()
            {
                data = _context.PerformMove(move.sessionId, move.revealedCards)
            };
        }
        /// <summary>
        /// Updates the board seed and clears all revealed cards of the specified session.
        /// </summary>
        /// <param name="update">Contains sessionId as well as the new board seed.</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult<DataResponse<GameSession>> UpdateSeed([FromForm] UpdateSeedParameters update)
        {
            return new DataResponse<GameSession>()
            {
                data = _context.UpdateSeed(update.sessionId, update.newSeed)
            };
        }
    }
}
