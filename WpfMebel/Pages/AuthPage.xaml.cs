using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfMebel.Classes;
using WpfMebel.DBModel;

namespace WpfMebel.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
            var Login = TxtLogin.Text;
            var Password = PbPassword.Password;
            var User = ConnectionClass.connect.Users.Where(u => u.Login == Login && u.Password == Password).FirstOrDefault();
            if(User == null)
            {
                MessageBox.Show("Такого пользователя нет", "Ошибка авторизации");
                return;
            }
            else
            {
                App.CurrentUser = User;
                var UserRole = User.RoleId;
                switch (UserRole)
                {
                    case 1:
                        App.Current.MainWindow.WindowState = WindowState.Maximized;
                        NavigationService.Navigate(new MainPage(User));
                        break;
                    case 2:
                        App.Current.MainWindow.WindowState = WindowState.Maximized;
                        NavigationService.Navigate(new MainPage(User));
                        break;
                    case 3:
                        App.Current.MainWindow.WindowState = WindowState.Maximized;
                        NavigationService.Navigate(new MainPage(User));
                        break;
                    default:
                        
                        break;
                }
            }
        }

        private void BtnAuthGuest_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.WindowState = WindowState.Maximized;
            NavigationService.Navigate(new MainPage(App.CurrentUser = null));
        }
    }
}
