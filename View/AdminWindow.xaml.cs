using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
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
using Microsoft.VisualBasic;

namespace PicBulShoeShop_1.View
{
    public partial class AdminWindow : Window
    {
        private PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities();
        private bool _isAscending = true;

        public AdminWindow()
        {
            InitializeComponent();
            LoadProduct();
            LoadOrder();
        }

        private void LoadProduct()
        {
            productItem.ItemsSource = db.Product.ToList();
        }

        private void LoadOrder()
        {
            orderItem.ItemsSource = db.Order.ToList();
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

        private void sortCmbBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sortCmbBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string selectedType = selectedItem.Tag.ToString();

                using (PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities())
                {
                    if (selectedType == "Все")
                    {
                        productItem.ItemsSource = db.Product.ToList();
                    }
                    else
                    {
                        productItem.ItemsSource = db.Product
                                                    .Where(p => p.type == selectedType)
                                                    .ToList();
                    }
                }
            }
        }

        private void searchBt_Click(object sender, RoutedEventArgs e)
        {
            {
                string search = searchTxtBox.Text;

                productItem.ItemsSource = db.Product
                                                    .Where(p => p.title.Contains(search))
                                                    .ToList();
            }
        }

        private void appendBt_Click(object sender, RoutedEventArgs e)
        {
            string input = Interaction.InputBox("Введите новый ID товара:", "Запрос данных", "");

            if (string.IsNullOrEmpty(input)) return;

            var newProduct = new Product()
            {
                id = input, image = "/Resources/Images/picture.png",
            };

            db.Product.Add(newProduct);
            db.SaveChanges();

            LoadProduct();
        }

        private void updateBt_Click(object sender, RoutedEventArgs e)
        {
            productItem.CommitEdit(DataGridEditingUnit.Row, true);

            db.SaveChanges();
            LoadProduct();
        }

        private void deleteBt_Click(object sender, RoutedEventArgs e)
        {
            var selected_product = productItem.SelectedItem as Product;
            
            if (selected_product == null)
            {
                MessageBox.Show("Выбирите товар!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            db.Product.Remove(selected_product);
            db.SaveChanges();

            LoadProduct();
        }
    }
}