using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FetchWords.Tests
{
    /// <summary>
    /// HTTP-level checks of the contract the frontend (wwwroot/frontend/scripts/api.js) depends on:
    /// jQuery $.post form bodies with "name[]" array keys, and { success, data } JSON with these exact property names.
    /// </summary>
    [TestClass]
    public class SessionApiTests
    {
        private static WebApplicationFactory<Program> _app;
        private static HttpClient _client;

        [ClassInitialize]
        public static void StartApp(TestContext _)
        {
            _app = new WebApplicationFactory<Program>();
            _client = _app.CreateClient();
        }

        [ClassCleanup]
        public static void StopApp()
        {
            _client.Dispose();
            _app.Dispose();
        }

        /// <summary>Posts the way jQuery's $.post(url, object) does: form-encoded, arrays as repeated "name[]" keys.</summary>
        private static async Task<JsonElement> JQueryPostAsync(string action, params (string Key, string Value)[] fields)
        {
            var form = new FormUrlEncodedContent(fields.Select(f => new KeyValuePair<string, string>(f.Key, f.Value)));
            var response = await _client.PostAsync("/api/Session/" + action, form);
            return await ReadJsonAsync(response);
        }

        private static async Task<JsonElement> GetSessionAsync(string sessionId)
        {
            var response = await _client.GetAsync("/api/Session/GetSession?sessionId=" + Uri.EscapeDataString(sessionId));
            return await ReadJsonAsync(response);
        }

        private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
        {
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("application/json", response.Content.Headers.ContentType?.MediaType);
            return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement;
        }

        private static int[] RevealedCards(JsonElement session) =>
            session.GetProperty("sessionBoard").GetProperty("revealedCards").EnumerateArray().Select(e => e.GetInt32()).ToArray();

        private static async Task<string> CreateSessionAsync(string seed, params int[] revealedCards)
        {
            var fields = new List<(string, string)> { ("boardSeed", seed) };
            fields.AddRange(revealedCards.Select(c => ("revealedCards[]", c.ToString())));
            var created = await JQueryPostAsync("CreateSession", fields.ToArray());
            Assert.IsTrue(created.GetProperty("success").GetBoolean());
            return created.GetProperty("data").GetProperty("sessionId").GetString();
        }

        [TestMethod]
        public async Task CreateSession_BindsJQueryFormArrays()
        {
            var created = await JQueryPostAsync("CreateSession", ("boardSeed", "balformax"), ("revealedCards[]", "0"), ("revealedCards[]", "4"));

            Assert.IsTrue(created.GetProperty("success").GetBoolean());
            var data = created.GetProperty("data");
            Assert.AreEqual(6, data.GetProperty("sessionId").GetString().Length);
            Assert.AreEqual("balformax", data.GetProperty("sessionBoard").GetProperty("boardSeed").GetString());
            CollectionAssert.AreEqual(new[] { 0, 4 }, RevealedCards(data));
        }

        [TestMethod]
        public async Task CreateSession_WithoutRevealedCards_ReturnsEmptyList()
        {
            // jQuery leaves empty arrays out of the form body entirely.
            var created = await JQueryPostAsync("CreateSession", ("boardSeed", "balformax"));
            CollectionAssert.AreEqual(Array.Empty<int>(), RevealedCards(created.GetProperty("data")));
        }

        [TestMethod]
        public async Task GetSession_ReturnsCreatedSession()
        {
            var sessionId = await CreateSessionAsync("balformax", 3);
            var fetched = await GetSessionAsync(sessionId);

            Assert.IsTrue(fetched.GetProperty("success").GetBoolean());
            Assert.AreEqual(sessionId, fetched.GetProperty("data").GetProperty("sessionId").GetString());
            CollectionAssert.AreEqual(new[] { 3 }, RevealedCards(fetched.GetProperty("data")));
        }

        [TestMethod]
        public async Task GetSession_UnknownId_ReturnsSuccessFalseWithNullData()
        {
            var fetched = await GetSessionAsync("nope!!");
            Assert.IsFalse(fetched.GetProperty("success").GetBoolean());
            Assert.AreEqual(JsonValueKind.Null, fetched.GetProperty("data").ValueKind);
        }

        [TestMethod]
        public async Task PerformMove_ReplacesRevealedCards()
        {
            var sessionId = await CreateSessionAsync("balformax", 0);
            var moved = await JQueryPostAsync("PerformMove", ("sessionId", sessionId), ("revealedCards[]", "0"), ("revealedCards[]", "7"));

            Assert.IsTrue(moved.GetProperty("success").GetBoolean());
            var fetched = await GetSessionAsync(sessionId);
            CollectionAssert.AreEqual(new[] { 0, 7 }, RevealedCards(fetched.GetProperty("data")));
        }

        [TestMethod]
        public async Task UpdateSeed_ChangesSeedAndClearsRevealedCards()
        {
            var sessionId = await CreateSessionAsync("balformax", 1, 2);
            var updated = await JQueryPostAsync("UpdateSeed", ("sessionId", sessionId), ("newSeed", "newseed!"));

            var data = updated.GetProperty("data");
            Assert.AreEqual("newseed!", data.GetProperty("sessionBoard").GetProperty("boardSeed").GetString());
            CollectionAssert.AreEqual(Array.Empty<int>(), RevealedCards(data));
        }

        [TestMethod]
        public async Task Root_ServesTheGamePage()
        {
            var response = await _client.GetAsync("/");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            StringAssert.Contains(await response.Content.ReadAsStringAsync(), "frontend/scripts/api.js");

            var script = await _client.GetAsync("/frontend/scripts/api.js");
            Assert.AreEqual(HttpStatusCode.OK, script.StatusCode);
        }
    }
}
