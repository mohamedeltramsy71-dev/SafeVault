using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace SafeVault.Tests
{
    public class XssTests : IClassFixture<SafeVaultWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public XssTests(SafeVaultWebApplicationFactory factory)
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

        [Theory]
        [InlineData("<script>alert('xss')</script>")]
        [InlineData("<img src=x onerror=alert('xss')>")]
        [InlineData("<svg/onload=alert('xss')>")]
        public async Task CreateNote_WithXssPayload_ReturnsSanitizedContent(string xssPayload)
        {
            // Arrange
            string token = await GetTokenAsync("user", "User123!");
            var request = new HttpRequestMessage(HttpMethod.Post, "/api/notes");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = JsonContent.Create(new
            {
                Title = xssPayload,
                Content = xssPayload
            });

            // Act
            var response = await _client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            // Assert — response should encode tags, preventing execution
            Assert.DoesNotContain("<script>", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<svg", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("<img", body, StringComparison.OrdinalIgnoreCase);
            
            // Check that it's encoded or does not contain starting brackets
            Assert.True(body.Contains("&lt;script&gt;") || body.Contains("&lt;img") || body.Contains("&lt;svg"));
        }

        [Fact]
        public async Task SecurityHeaders_ArePresent()
        {
            // Act
            var response = await _client.GetAsync("/api/auth/login");

            // Assert — verify security headers are set
            Assert.True(response.Headers.Contains("X-Content-Type-Options"));
            Assert.True(response.Headers.Contains("X-Frame-Options"));
            Assert.True(response.Headers.Contains("Content-Security-Policy"));
            Assert.True(response.Headers.Contains("X-XSS-Protection"));
            Assert.True(response.Headers.Contains("Referrer-Policy"));
            Assert.True(response.Headers.Contains("Permissions-Policy"));
        }
    }
}
