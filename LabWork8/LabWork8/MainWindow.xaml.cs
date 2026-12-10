using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LabWork8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var passwordBox = FindName("PasswordBoxId") as PasswordBox ?? GetPasswordBox();

            string login = LoginTextBox.Text;
            string password = passwordBox?.Password ?? "";

            var result = UserService.Authenticate(login, password);

            if (result.IsSuccess)
            {
                WelcomeWindow.welcomeWindow = new WelcomeWindow(login, result.Role);
                welcomeWindow.Show();
                this.Close();
            }
            else
            {
                ErrorMessageTextBlock.Text = result.Message;
            }
        }

        private PasswordBox GetPasswordBox()
        {
            return (PasswordBox)LogicalTreeHelper.FindLogicalNode(this, "PasswordBoxId"); 
        }
    }
}