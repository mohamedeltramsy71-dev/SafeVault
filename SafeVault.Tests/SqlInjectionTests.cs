using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace SafeVault.Tests
{
    public class SqlInjectionTests : IClassFixture<SafeVaultWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public SqlInjectionTests(SafeVaultWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("' OR '1'='1")]
        [InlineData("'; DROP TABLE Users; --")]
        [InlineData("' UNION SELECT * FROM Users --")]
        [InlineData("admin'--")]
        [InlineData("1; EXEC xp_cmdshell('dir')")]
        public async Task Login_WithSqlInjectionPayloads_ReturnsUnauthorized(string maliciousUsername)
        {
            // Arrange
            var payload = new
            {
                Username = maliciousUsername,
                Password = "anyPassword123!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/login", payload);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Theory]
        [InlineData("' OR '1'='1")]
        [InlineData("'; DROP TABLE Users; --")]
        [InlineData("admin'--")]
        public async Task Register_WithSqlInjectionInUsername_ReturnsBadRequest(string maliciousUsername)
        {
            // Arrange — SQLi payloads contain special chars, so username validation rejects them
            var payload = new
            {
                Username = maliciousUsername,
                Password = "Password123!",
                Email = "sqli@test.com"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/auth/register", payload);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
