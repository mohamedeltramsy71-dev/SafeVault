using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace SafeVault.Tests
{
    public class RbacTests : IClassFixture<SafeVaultWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public RbacTests(SafeVaultWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        private async Task<string> GetTokenAsync(string username, string password)
        {
            var response = await _client.PostAsJsonAsync("/api/auth/login", new
            {
                Username = username,
                Password = password
            });

            response.EnsureSuccessStatusCode();
            var doc = await response.Content.ReadFromJsonAsync<JsonElement>();
            return doc.GetProperty("token").GetString()!;
        }

        [Fact]
        public async Task GetAllNotes_AsAdmin_Returns200()
        {
            // Arrange
            string token = await GetTokenAsync("admin", "Admin123!");
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/notes/all");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetAllNotes_AsUser_Returns403()
        {
            // Arrange
            string token = await GetTokenAsync("user", "User123!");
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/notes/all");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task DeleteNote_AsUser_Returns403()
        {
            // Arrange
            string token = await GetTokenAsync("user", "User123!");
            var request = new HttpRequestMessage(HttpMethod.Delete, "/api/notes/1");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(request);

            // Assert
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task DeleteNote_AsAdmin_ReturnsNotFoundOrOk()
        {
            // Arrange
            string token = await GetTokenAsync("admin", "Admin123!");
            var request = new HttpRequestMessage(HttpMethod.Delete, "/api/notes/999"); // Note does not exist
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Act
            var response = await _client.SendAsync(request);

            // Assert (404 NotFound means the user bypassed authentication and RBAC checks, since the note doesn't exist)
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
