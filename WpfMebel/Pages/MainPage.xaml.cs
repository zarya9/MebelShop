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
using WpfMebel.DBModel;

namespace WpfMebel.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private Users CurrentUser;
        public MainPage(Users Users)
        {
            InitializeComponent();
            DataContext = Users;
        }

        private void BtnProduct_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate( new ProductsPage(CurrentUser));
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new OrdersPage(CurrentUser));
        }

        private void BtnLogOut_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            App.Current.MainWindow.WindowState = WindowState.Normal;
            NavigationService.GoBack();
        }
    }
}
