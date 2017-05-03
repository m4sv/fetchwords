using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using KodeNamesBackend.Models;
using KodeNamesBackend.Interfaces;
using KodeNamesBackend.Providers;

namespace KnDSessionBackend.Controllers
{
    public class SessionController : ApiController
    {
        readonly ISessionProvider _context = null;
        List<GameSession> _sessions = null;
        public SessionController()
        {
            //_sessions = new List<GameSession>();
            //_context = new SessionProvider(ref _sessions);
            _context = new SessionProvider();
        }

        /// <summary>
        /// Creates a new session provided the Game Board.
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        [HttpPost]
        public IHttpActionResult CreateSession(GameBoard board)
        {
            _context.DestroyOldSessions();
            var response = new DataResponse<GameSession>()
            {
                data = _context.CreateSession(board)
            };
            return Json(response);
        }

        /// <summary>
        /// Retrieves an unexpired session when provided the session Id.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        [HttpGet]
        public IHttpActionResult GetSession(string sessionId)
        {
            _context.DestroyOldSessions();
            var response = new DataResponse<GameSession>()
            {
                data = _context.GetSession(sessionId)
            };
            return Json(response);
        }
        /// <summary>
        /// Updates the provided session with the provided board.
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="board"></param>
        /// <returns></returns>
        [HttpPost]
        public IHttpActionResult PerformMove(string sessionId, GameBoard board)
        {
            var response = new DataResponse<GameSession>()
            {
                data = _context.PerformMove(sessionId, board)
            };
            return Json(response);
        }
    }
}
