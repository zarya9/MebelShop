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
using System.Windows.Shapes;
using WpfMebel.Classes;
using WpfMebel.DBModel;

namespace WpfMebel.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditAddOrder.xaml
    /// </summary>
    public partial class EditAddOrder : Window
    {
        private Order CurrentOrder;
        public EditAddOrder(Order Orders = null)
        {
            InitializeComponent();
            CurrentOrder = Orders ?? new Order();
            if (Orders == null)
            {
                CurrentOrder.DateOrder = DateTime.Now;
                CurrentOrder.DateDeliver = DateTime.Now;
            }
            DgOrderItem.ItemsSource = ConnectionClass.connect.OrderProduct.ToList();
            DgProduct.ItemsSource = ConnectionClass.connect.Product.ToList();
            CmbxAddressOrder.ItemsSource = ConnectionClass.connect.DeliveryPoint.ToList();
            CmbxStatusOrder.ItemsSource = ConnectionClass.connect.OrderStatus.ToList();

            this.DataContext = CurrentOrder;
        }

        private void DgProduct_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if(DgProduct.SelectedItem is Product SelectedProduct)
            {
                ConnectionClass.connect.OrderProduct.Add(new OrderProduct { OrderId = CurrentOrder.Id, ProductId = SelectedProduct.Id, Count = 1});
                ConnectionClass.connect.SaveChanges();
                Refresh();
            }
        }

        private void DgOrderItem_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DgProduct.SelectedItem is OrderProduct SelectedOrdProd)
            {
                ConnectionClass.connect.OrderProduct.Remove(SelectedOrdProd);
                ConnectionClass.connect.SaveChanges();
                Refresh();
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrder.Id == 0)
            {
                CurrentOrder.Articul = "ПРОБНЫЙ";
                ConnectionClass.connect.Order.Add(CurrentOrder);
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Заказ добавлен");
                Refresh();
            }
            else
            {
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Заказ изменен");
                Refresh();
            }
        }

        private void Refresh()
        {
            DgOrderItem.ItemsSource = null;
            DgOrderItem.ItemsSource = ConnectionClass.connect.OrderProduct.ToList();
            DgProduct.ItemsSource = null;
            DgProduct.ItemsSource = ConnectionClass.connect.Product.ToList();
        }
    }
}
