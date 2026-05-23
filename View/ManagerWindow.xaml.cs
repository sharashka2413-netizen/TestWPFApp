using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// <summary>
    /// Логика взаимодействия для ManagerWindow.xaml
    /// </summary>
    public partial class ManagerWindow : Window
    {
        private bool _isAscending = true;
        public ManagerWindow()
        {
            InitializeComponent();
            LoadProduct();
            LoadOrder();
        }

        private void LoadProduct()
        {
            using (PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities())
            {
                productItem.ItemsSource = db.Product.ToList();
            }
        }

        private void LoadOrder()
        {
            using (PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities())
            {
                orderItem.ItemsSource = db.Order.ToList();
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

        private void searchBt_Click(object sender, RoutedEventArgs e)
        {
            using (PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities())
            {
                string search = searchTxtBox.Text;

                productItem.ItemsSource = db.Product
                                                    .Where(p => p.title == search)
                                                    .ToList();
            }
        }
    }
}