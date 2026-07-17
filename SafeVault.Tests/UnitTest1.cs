using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace SafeVault.Tests
{
    public class RegistrationEdgeCaseTests : IClassFixture<SafeVaultWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public RegistrationEdgeCaseTests(SafeVaultWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_DuplicateUsername_ReturnsBadRequest()
        {
            // The seeded user "user" already exists
            var payload = new
            {
                Username = "user",
                Password = "Password123!",
                Email = "different@example.com"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", payload);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("already registered", content);
        }

        [Fact]
        public async Task Register_DuplicateEmail_ReturnsBadRequest()
        {
            var payload = new
            {
                Username = "uniqueuser123",
                Password = "Password123!",
                Email = "user@safevault.com" // seeded user's email
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", payload);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
