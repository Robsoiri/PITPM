using System.Windows;

namespace LabWork8
{
    public partial class WelcomeWindow : Window
    {
        public WelcomeWindow(string login, string role)
        {
            InitializeComponent();
            WelcomeTextBlock.Text = $"Добро пожаловать, {login}, ваша роль - {role}.";
        }
    }
}
