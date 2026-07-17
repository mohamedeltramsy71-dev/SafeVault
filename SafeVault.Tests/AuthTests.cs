using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace SafeVault.Tests
{
    public class AuthTests : IClassFixture<SafeVaultWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public AuthTests(SafeVaultWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_WithValidData_ReturnsSuccess()
        {
            // Arrange
            var payload = new
            {
                Username = "newuser",
                Password = "Password123!",
                Email = "newuser@example.com"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/register", payload);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("User registered successfully.", content);
        }

        [Fact]
        public async Task Login_WithCorrectCredentials_ReturnsJwtToken()
        {
            // Arrange
            var payload = new
            {
                Username = "user",
                Password = "User123!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/login", payload);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var doc = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(doc.TryGetProperty("token", out var tokenProp));
            Assert.False(string.IsNullOrEmpty(tokenProp.GetString()));
        }

        [Fact]
        public async Task Login_WithWrongPassword_ReturnsUnauthorized()
        {
            // Arrange
            var payload = new
            {
                Username = "user",
                Password = "WrongPassword123!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/login", payload);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
