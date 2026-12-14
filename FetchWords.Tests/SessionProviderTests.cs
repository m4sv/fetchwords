using System;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FetchWords.Interfaces;
using FetchWords.Providers;
using FetchWords.Models;
using System.Linq;
using System.Threading;
using System.Collections.Generic;

namespace FetchWords.Tests
{
    [TestClass]
    public class SessionProviderTests
    {
        private const int sessionTimeout = 3600;
        private readonly ISessionProvider _sessionProvider = null;
        private GameBoard dummyBoard = null;
        public SessionProviderTests()
        {
            _sessionProvider = new SessionProvider(sessionTimeout);
            createDummyBoard();
        }

        void createDummyBoard()
        {
            dummyBoard = new GameBoard()
            {
                boardSeed = "balformax",
                revealedCards = { 0, 1, 4, 24, 16 },
            };
        }

        [TestMethod]
        public void GetNewSessionId_FunctionalTests()
        {
            var acceptableChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var result = _sessionProvider.GetNewSessionId();
            Assert.IsNotNull(result, "Generated session key is null.");
            Assert.AreEqual(6, result.Length, "Generated Session key is not the correct length");
            foreach(var c in result)
            {
                Assert.Contains(c.ToString(), acceptableChars, "Generated character ["+c.ToString()+"] is not a valid character.");
            }
        }

        [TestMethod]
        public void CreateSession_FunctionalTests()
        {
            var resultSession = _sessionProvider.CreateSession(dummyBoard);
            var storedSession = _sessionProvider.GetSession(resultSession.sessionId);

            Assert.IsNotNull(resultSession.sessionId, "Created Session is null");
            Assert.AreEqual(resultSession, storedSession, "Created session is not the same as the stored session");
        }

        [TestMethod]
        public void PerformMove_FunctionalTests()
        {
            var move = 9;
            var session = _sessionProvider.CreateSession(dummyBoard);
            var oldlastMoveTime = session.lastMoveTime;
            var boardMove = new GameBoard(session.sessionBoard);
            boardMove.revealedCards.Add(move);

            var resultSession = _sessionProvider.PerformMove(session.sessionId, boardMove.revealedCards);

            Thread.Sleep(2000); // sleep for 2 seconds for timer update check.

            var retrievedSession = _sessionProvider.GetSession(session.sessionId);

            Assert.AreEqual(resultSession, retrievedSession, "Returned session is not the same as the stored session.");
            Assert.Contains(move, retrievedSession.sessionBoard.revealedCards, "revealedCards does not contain added card.");
            Assert.AreNotEqual(oldlastMoveTime, resultSession.lastMoveTime, "The value of lastMoveTime is not being changed during performSession.");
        }

        [TestMethod]
        public void PerformMove_InvalidSessionCheck()
        {
            var result = _sessionProvider.PerformMove("NotAnActualSession", new List<int>() { 1, 2, 3 });
            Assert.IsNull(result, "Unassigned Sessions should return null");
        }

        [TestMethod]
        public void UpdateSeed_FunctionalTests()
        {
            var session = new GameSession(_sessionProvider.CreateSession(dummyBoard));
            Thread.Sleep(2000); // sleep for 2 seconds for timer update check.
            var result = _sessionProvider.UpdateSeed(session.sessionId, "newseed!");

            Assert.AreNotEqual(result.sessionBoard.boardSeed, session.sessionBoard.boardSeed, "New board seed is not being set by replacement value.");
            Assert.AreEqual("newseed!", result.sessionBoard.boardSeed, "New board seed is not being set to the correct value.");
            Assert.IsEmpty(result.sessionBoard.revealedCards, "Revealed cards are not being reset on new seed value.");
            Assert.IsTrue(result.lastMoveTime > session.lastMoveTime, "Last Move Time is not being updated on new seed value.");
        }

        [TestMethod]
        public void DestroyOldSessions_FunctionalTests()
        {
            var createdSession = _sessionProvider.CreateSession(dummyBoard);
            // GetSession hands back the stored instance itself, so changing it ages the stored session.
            var sessionReference = _sessionProvider.GetSession(createdSession.sessionId);

            Assert.IsNotNull(sessionReference, "Newly created session reference was not found.");

            sessionReference.lastMoveTime = DateTime.UtcNow.AddHours(-1 * (sessionTimeout+1));
            _sessionProvider.DestroyOldSessions();
            var hopefullyEmptySession = _sessionProvider.GetSession(createdSession.sessionId);

            Assert.IsNull(hopefullyEmptySession, "Old session was not deleted.");
        }

        [TestMethod]
        public void DestroyOldSessions_TimeoutCheck()
        {
            // Reads the web app's real configuration (FetchWords/appsettings.json).
            using var app = new WebApplicationFactory<Program>();
            var configuration = app.Services.GetRequiredService<IConfiguration>();
            int timeout = 0;
            int.TryParse(configuration["sessionTimeout"], out timeout);
            Assert.IsGreaterThan(0, timeout, "sessionTimeout variable is 0 or missing in appsettings.json.");
        }
    }
}
