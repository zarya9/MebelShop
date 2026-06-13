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
using WpfMebel.Windows;

namespace WpfMebel.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private Users _CurrentUser;
        public OrdersPage(Users User)
        {
            InitializeComponent();
            User = App.CurrentUser;
            DataContext = User;
            LvOrders.ItemsSource = ConnectionClass.connect.Order.ToList();
            if(User.RoleId == 2)
            {
                SPOrdersCrud.Visibility = Visibility.Hidden;
            }
            Refresh();
        }

        private void Refresh()
        {
            LvOrders.ItemsSource = null;
            LvOrders.ItemsSource = ConnectionClass.connect.Order.ToList();

        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var AddOrder = new EditAddOrder(new Order());
            AddOrder.ShowDialog();
            Refresh();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var SelectedOrder = LvOrders.SelectedItem as Order;
            if (SelectedOrder != null)
            {
                ConnectionClass.connect.Order.Remove(SelectedOrder);
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Заказ успешно удален", "Удаление заказа", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            Refresh();
        }

        private void LvOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var SelectedOrder = LvOrders.SelectedItem as Order;
            var EditOrder = new EditAddOrder(SelectedOrder);
            EditOrder.ShowDialog();
            Refresh();
        }
    }
}
