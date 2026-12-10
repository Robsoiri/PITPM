using Xunit;
using PasswordUtils;

namespace PasswordUtils.Tests
{
    public class PasswordValidatorTests
    {
        [Theory]
        [InlineData("Password123")]
        [InlineData("abc12345")]
        [InlineData("A1b2C3d4E5")]
        public void ValidatePassword_validPasswords_ReturnsTrue(string password)
        {
            bool result = PasswordValidator.ValidatePassword(password);
            Assert.True(result);
        }

        [Theory]
        [InlineData("Pass1")]
        [InlineData("Password")]
        [InlineData("12345678")]
        [InlineData("Пароль123")]
        [InlineData("")]
        [InlineData(null)]
        public void ValidatePassword_validPasswords_ReturnsFalse(string password)
        {
            bool result = PasswordValidator.ValidatePassword(password);
            Assert.False(result);
        }

    }
}
