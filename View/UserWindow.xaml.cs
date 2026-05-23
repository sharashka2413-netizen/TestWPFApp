using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace PicBulShoeShop_1.View
{
    public partial class UserWindow : Window
    {
        private PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities();
        public List<Product> CartLst { get; set; } = new List<Product>();

        public UserWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
              productsGrid.ItemsSource = db.Product.ToList();
        }

        private void DataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.DataContext is Product item && item.sale >= 15)
            {
                e.Row.Background = (Brush)new BrushConverter().ConvertFromString("#2E8B57");
            }
            else
            {
                e.Row.Background = Brushes.Transparent;
            }
        }

        private void addToCartBt_Click(object sender, RoutedEventArgs e)
        {
            var selected_product = productsGrid.SelectedItem as Product;

            if (selected_product == null)
            {
                MessageBox.Show("Выберите товар!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CartLst.Add(selected_product);

            cartGrid.ItemsSource = null;
            cartGrid.ItemsSource = CartLst;

            MessageBox.Show($"Товар \"{selected_product.title}\" добавлен в корзину!");
        }

        private void delFromCartBt_Click(object sender, RoutedEventArgs e)
        {
            var selected_product = cartGrid.SelectedItem as Product;

            if (selected_product == null)
            {
                MessageBox.Show("Выберите товар в корзине для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            CartLst.Remove(selected_product);

            cartGrid.ItemsSource = null;
            cartGrid.ItemsSource = CartLst;
        }

        private void buyBt_Click(object sender, RoutedEventArgs e)
        {
            if (CartLst.Count == 0)
            {
                MessageBox.Show("Ваша корзина пуста!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Order newOrder = new Order
            {
                date_order = DateTime.Now,
                status = "Новый",
                get_code = 123,
                user_id = 1
            };
            db.Order.Add(newOrder);
            db.SaveChanges();

            foreach (var product in CartLst)
            {
                db.Order_item.Add(new Order_item
                {
                    order_id = newOrder.id,
                    product_id = product.id,
                    quantity = 1
                });
            }
            db.SaveChanges();

            CartLst.Clear();
            cartGrid.ItemsSource = null;
            MessageBox.Show("Куплено!");
        }
    }
}