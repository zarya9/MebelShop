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
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private Users CurrentUsers;
        public ProductsPage(Users Users)
        {
            InitializeComponent();
            Users = App.CurrentUser;
            DataContext = Users;
            if(Users == null)
            {
                SPFind.Visibility = Visibility.Hidden;
            }
            else
            {
                switch (Users.RoleId)
                {
                    case 1:
                        SPFind.Visibility = Visibility.Visible;
                        break;
                    case 2:
                        SPFind.Visibility = Visibility.Visible;
                        SPProductCrud.Visibility = Visibility.Hidden;
                        break;
                    default:
                        SPFind.Visibility = Visibility.Hidden;
                        break;
                }
            }
                
            LvProducts.ItemsSource = ConnectionClass.connect.Product.ToList();
        }

        private void LvProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var SelectedTovar = LvProducts.SelectedItem as Product;
            var EditAddTovar = new EditAddProduct(SelectedTovar);
            EditAddTovar.ShowDialog();
            Refresh();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var EditAddTovar = new EditAddProduct(new Product());
            EditAddTovar.ShowDialog();
            Refresh();

        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var Products = LvProducts.SelectedItem as Product;
            ConnectionClass.connect.Product.Remove(Products);
            ConnectionClass.connect.SaveChanges();
            MessageBox.Show("Удален");
            Refresh();
        }

        private void Refresh()
        {
            var query = ConnectionClass.connect.Product.AsQueryable();
            if (!string.IsNullOrEmpty(TxtSearch.Text))
            {
                query = query.Where(x => x.Name.Contains(TxtSearch.Text.Trim()) || x.Description.Contains(TxtSearch.Text.Trim()));
            }
            if (CmbxSortCount.SelectedItem is ComboBoxItem SelectedItemCount)
            {
                string Selected = SelectedItemCount.Content.ToString();
                switch (Selected)
                {
                    case "По возрастанию":
                        query = query.OrderBy(x => x.Count);
                        break;
                    case "По убыванию":
                        query = query.OrderByDescending(x => x.Count);
                        break;
                }
            }
            if (CmbxSortPrice.SelectedItem is ComboBoxItem SelectedItemPrice)
            {
                string Selected = SelectedItemPrice.Content.ToString();
                switch (Selected)
                {
                    case "По возрастанию":
                        query = query.OrderBy(x => x.Price);
                        break;
                    case "По убыванию":
                        query = query.OrderByDescending(x => x.Price);
                        break;
                }
            }
            if (CmbxFilter.SelectedItem is ComboBoxItem SelectedItemFilter)
            {
                int Selected = SelectedItemFilter.TabIndex;
                switch (Selected)
                {
                    case 1:
                        query = query.Where(x => x.Sale <= 10.99);
                        break;
                    case 2:
                        query = query.Where(x => x.Sale >= 11 && x.Sale <= 14.99);
                        break;
                    case 3:
                        query = query.Where(x => x.Sale >= 15);
                        break;
                }
            }
            LvProducts.ItemsSource = query.ToList();


        }

        private void CmbxSortCount_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            Refresh();
        }

        private void CmbxSortPrice_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }

        private void CmbxFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Refresh();
        }
    }
}
