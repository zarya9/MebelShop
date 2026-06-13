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
    /// Логика взаимодействия для EditAddProduct.xaml
    /// </summary>
    public partial class EditAddProduct : Window
    {
        private Product _CurrentProducts;
        public EditAddProduct( Product Products = null)
        {
            InitializeComponent();
            _CurrentProducts = Products ?? new Product();
            
            this.DataContext = _CurrentProducts;
            if (_CurrentProducts.Id == 0)
            {
                SPId.Visibility = Visibility.Hidden;
            }
            LoadData();
        }

        private void LoadData()
        {
            CmbxCategory.ItemsSource = ConnectionClass.connect.ProductCategory.ToList();
            CmbxDeliverer.ItemsSource = ConnectionClass.connect.Deliverer.ToList();
            CmbxEdIzm.ItemsSource = ConnectionClass.connect.EdIzm.ToList();
            CmbxManufacturer.ItemsSource = ConnectionClass.connect.Manufacturer.ToList();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (_CurrentProducts.Id == 0)
            {
                ConnectionClass.connect.Product.Add(_CurrentProducts);
                ConnectionClass.connect.SaveChanges();
            }
            else
            {
                ConnectionClass.connect.SaveChanges();
            }

            MessageBox.Show("Товар успешно сохранен", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void TxtPrice_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !System.Text.RegularExpressions.Regex.IsMatch(e.Text, @"^[0-9.]+$");
        }
    }
}
