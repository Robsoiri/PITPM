using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using FluentAssertions;
using System;
using System.IO;
using Xunit;

namespace WpfAuthApp.Tests
{
    public class AuthUiTests : IDisposable
    {
        private Application _app;
        private UIA3Automation _automation;

        private static readonly string AppPath = Path.GetFullPath(
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\..\LabWork8\bin\Debug\net10.0-windows\LabWork8.exe"));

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
            _automation?.Dispose();
        }

        private void TakeScreenshot(string testName)
        {
            var screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Screenshots");
            Directory.CreateDirectory(screenshotDir);

            using (var screenshot = Capture.Screen())
            {
                var filePath = Path.Combine(screenshotDir, $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                screenshot.ToFile(filePath);
            }
        }

        [Fact]
        public void Test1_SuccessfulLogin_Admin()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var passwordTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordBoxId"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Should().NotBeNull();
                passwordTextBox.Should().NotBeNull();
                loginButton.Should().NotBeNull();

                loginTextBox.Text = "admin";
                passwordTextBox.Text = "123";
                loginButton.Click();

                var welcomeWindow = Retry.WhileNull(() => _app.GetMainWindow(_automation), TimeSpan.FromSeconds(3)).Result;
                var welcomeText = welcomeWindow.FindFirstDescendant(cf => cf.ByAutomationId("WelcomeTextBlock"))?.AsLabel();

                welcomeText.Should().NotBeNull();
                welcomeText.Text.Should().Be("Добро пожаловать, admin, ваша роль - Администратор.");
            }
            finally
            {
                TakeScreenshot(nameof(Test1_SuccessfulLogin_Admin));
            }
        }

        [Fact]
        public void Test2_SuccessfulLogin_User()
        {
            try
            {
                var window = _app.GetMainWindow(_automation);

                var loginTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("LoginTextBox"))?.AsTextBox();
                var passwordTextBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordBoxId"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "user";
                passwordTextBox.Text = "qwe";
                loginButton.Click();

                var welcomeWindow = Retry.WhileNull(() => _app.GetMainWindow(_automation), TimeSpan.FromSeconds(3)).Result;
                var welcomeText = welcomeWindow.FindFirstDescendant(cf => cf.ByAutomationId("WelcomeTextBlock"))?.AsLabel();

                welcomeText.Should().NotBeNull();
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

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock"))?.AsLabel();

                errorText.Should().NotBeNull();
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

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock"))?.AsLabel();

                errorText.Should().NotBeNull();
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
                var passwordBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordBoxId"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "balbes";
                passwordBox.Text = "123";
                loginButton.Click();

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock"))?.AsLabel();

                errorText.Should().NotBeNull();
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
                var passwordBox = window.FindFirstDescendant(cf => cf.ByAutomationId("PasswordBoxId"))?.AsTextBox();
                var loginButton = window.FindFirstDescendant(cf => cf.ByName("Войти"))?.AsButton();

                loginTextBox.Text = "admin";
                passwordBox.Text = "awd";
                loginButton.Click();

                var errorText = window.FindFirstDescendant(cf => cf.ByAutomationId("ErrorMessageTextBlock"))?.AsLabel();

                errorText.Should().NotBeNull();
                errorText.Text.Should().Be("Неверный пароль!");
            }
            finally
            {
                TakeScreenshot(nameof(Test6_WrongPassword_ShowsError));
            }
        }
    }
}
