using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using FluentAssertions;
using System.Text.RegularExpressions;

namespace WpfAuthApp.Tests
{
    public class AuthUiTests : IDisposable
    {
        private Application _app;
        private UIA3Automation _automation;

        private const string AppPath = @"C:\Users\221\Students\ISPP-55\LabWork8\WpfAuthApp.Tests\AuthUiTests.cs";

        public AuthUiTests() 
        {
            _app = Application.Launch(AppPath);
            _automation = new UIA3Automation();
        }

        public void Dispose()
        {
            if (_app != null && !_app.HasExited)
            {
                _app.Close();
            }
        }

        private void TakeScreenshot(string testName)
        {
            var screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(screenshotDir);

            using (var screenshot = Capture.Screen())
            {
                var filePath = Path.Combine(screenshotDir, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.ping");
                screenshot.ToFile(filePath);
            }
        }

        [Fact]
        public void Test1_SuccessfulLogin_admin()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var passwordTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordTextBox"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Should().NotBeNull();
                passwordTextBox.Should().NotBeNull();
                loginButton.Should().NotBeNull();

                loginTextBox.Text = "admin";
                passwordTextBox.Text = "123";
                loginButton.Click();

                var welcomeWindow = Retry.WhileNull(() => _app.GetMainWindow(_automation), TimeSpan.FromSeconds(3)).Result;
                var welcomeText = welcomeWindow.FindFirstDescendant(cf => cf.ByAutomationId("welcomeTextBlock"))?.AsLabel();

                welcomeText.Text.Should().Be("Добро пожаловать, admin, ваша роль - Администратор.");
            }
            finally
            {
                TakeScreenshot(nameof(Test1_SuccessfulLogin_admin));
            }
        }

        [Fact]
        public void Test2_SuccessfulLogin_User()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var passwordTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordTextBox"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "user";
                passwordTextBox.Text = "qwe";
                loginButton.Click();

                var welcomeWindow = Retry.WhileNull(() => _app.GetMainWindow(_automation), TimeSpan.FromSeconds(3)).Result;
                var welcomeText = welcomeWindow.FindFirstDescendant(cf => cf.ByAutomationId("welcomeTextBlock"))?.AsLabel();

                welcomeText.Text.Should().Be("Добро пожаловать, user, ваша роль - Пользователь.");
            }
            finally
            {
                TakeScreenshot(nameof(Test2_SuccessfulLogin_User));
            }
        }

        [Fact]
        public void Test3_EmptyFields_ShowsError()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();
                loginButton.Click();

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock")).AsLabel();

                errorText.Text.Should().Be("Заполните логин и пароль!");
            }
            finally
            {
                TakeScreenshot(nameof(Test3_EmptyFields_ShowsError));
            }
        }

        [Fact]
        public void Test4_EmptyPassword_ShowsError()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "admin";
                loginButton.Click();

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock")).AsLabel();
                errorText.Text.Should().Be("Введите пароль!");
            }
            finally
            {
                TakeScreenshot(nameof(Test4_EmptyPassword_ShowsError));
            }
        }

        [Fact]
        public void Test5_UserNotFound_ShowsError()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var passwordBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordTextBox"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "balbes";
                passwordBox.Text = "123";
                loginButton.Click();

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock")).AsLabel();
                errorText.Text.Should().Be("Пользователь с таким логином не найден!");
            }
            finally
            {
                TakeScreenshot(nameof(Test5_UserNotFound_ShowsError));
            }
        }

        [Fact]
        public void Test6_WrongPassword_ShowsError()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var passwordBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordTextBox"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "admin";
                passwordBox.Text = "awd";
                loginButton.Click();
                
                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock")).AsLabel();
                errorText.Text.Should().Be("Неверный пароль!");
            }
            finally
            {
                TakeScreenshot(nameof(Test6_WrongPassword_ShowsError))
            }
        }
    }
}
