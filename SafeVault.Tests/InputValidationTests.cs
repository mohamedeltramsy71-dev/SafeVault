using SafeVault.Api.Services;
using Xunit;

namespace SafeVault.Tests
{
    public class InputValidationTests
    {
        private readonly ValidationService _validationService;

        public InputValidationTests()
        {
            _validationService = new ValidationService();
        }

        [Fact]
        public void SanitizeInput_EncodesScriptTags()
        {
            // Arrange
            string input = "<script>alert('xss')</script>Hello";

            // Act
            string actual = _validationService.SanitizeInput(input);

            // Assert — HTML-encoded output should not contain raw script tags
            Assert.DoesNotContain("<script>", actual);
            Assert.Contains("&lt;script&gt;", actual);
            Assert.Contains("Hello", actual);
        }

        [Fact]
        public void ValidateUsername_RejectsSpecialChars()
        {
            // Arrange
            string username = "admin'; DROP TABLE";

            // Act
            bool result = _validationService.ValidateUsername(username);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ValidateUsername_AcceptsValidInput()
        {
            // Arrange
            string username = "khater123";

            // Act
            bool result = _validationService.ValidateUsername(username);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("plainaddress")]
        [InlineData("#@%^%#$@#$@#.com")]
        [InlineData("@example.com")]
        [InlineData("Joe Smith <email@example.com>")]
        [InlineData("email.example.com")]
        [InlineData("email@example@example.com")]
        public void ValidateEmail_RejectsInvalidFormat(string email)
        {
            // Act
            bool result = _validationService.ValidateEmail(email);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("email@example.com")]
        [InlineData("firstname.lastname@example.com")]
        [InlineData("email@subdomain.example.com")]
        public void ValidateEmail_AcceptsValidFormat(string email)
        {
            // Act
            bool result = _validationService.ValidateEmail(email);

            // Assert
            Assert.True(result);
        }

        [Theory]
        [InlineData("weak")]              // Too short
        [InlineData("NoSpecialChar12")]  // Missing special char
        [InlineData("nospecialchar!2")]  // Missing uppercase char
        [InlineData("NOSPECIALCHAR!B")]  // Missing digit
        [InlineData("NoDigit!!!")]       // Missing digit
        public void ValidatePassword_RejectsWeakPassword(string password)
        {
            // Act
            bool result = _validationService.ValidatePassword(password);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ValidatePassword_AcceptsStrongPassword()
        {
            // Arrange
            string password = "Password123!";

            // Act
            bool result = _validationService.ValidatePassword(password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void ValidatePassword_RejectsExcessivelyLongPassword()
        {
            // BCrypt truncates at 72 bytes — reject passwords beyond this limit
            string longPassword = new string('A', 73) + "1!";

            bool result = _validationService.ValidatePassword(longPassword);

            Assert.False(result);
        }

        [Fact]
        public void SanitizeInput_EncodesHtmlEntities()
        {
            // Arrange
            string input = "<img src=x onerror=alert('xss')>";

            // Act
            string sanitized = _validationService.SanitizeInput(input);

            // Assert — should be HTML-encoded, so it starts with &lt;img
            Assert.DoesNotContain("<img", sanitized);
            Assert.Contains("&lt;img", sanitized); // HTML-encoded
        }
    }
}
