using System.Windows;

namespace LabWork8
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordBoxControl.Password;

            var result = UserService.Authenticate(login, password);

            if (result.IsSuccess)
            {
                WelcomeWindow welcomeWindow = new WelcomeWindow(login, result.Role);
                welcomeWindow.Show();
                this.Close();
            }
            else
            {
                ErrorMessageTextBlock.Text = result.Message;
            }
        }
    }
}
