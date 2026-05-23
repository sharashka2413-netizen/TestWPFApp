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

namespace PicBulShoeShop_1.View
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AuthorizationBt_Click(object sender, RoutedEventArgs e)
        {
            using (PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities())
            {
                User user = db.User.FirstOrDefault(u => u.login == loginTxtBox.Text && u.password == passwordTxtBox.Password);
                if (user != null)
                {
                    if (user.role == "Авторизированный клиент")
                    {
                        MessageBox.Show($"Вы успешно вошли в профиль, {user.login}!", "Клиент", MessageBoxButton.OK, MessageBoxImage.Information);
                        UserWindow userWindow = new UserWindow();
                        userWindow.Show();
                        this.Close();
                    }
                    else if (user.role == "Менеджер")
                    {
                        MessageBox.Show($"Вы успешно вошли в профиль, {user.login}!", "Менеджер", MessageBoxButton.OK, MessageBoxImage.Information);
                        ManagerWindow manageWindow = new ManagerWindow();
                        manageWindow.Show();
                        this.Close();
                    }
                    else if (user.role == "Администратор")
                    {
                        MessageBox.Show($"Вы успешно вошли в профиль, {user.login}!", "Админ", MessageBoxButton.OK, MessageBoxImage.Information);
                        AdminWindow admWindow = new AdminWindow();
                        admWindow.Show();
                        this.Close();
                    }
                }
                else { MessageBox.Show("Ошибка! Перепроверьте данные!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error); }
            }
        }

        private void RegistrationBt_Click(object sender, RoutedEventArgs e)
        {
            using (PicBulShoeShop_1Entities db = new PicBulShoeShop_1Entities())
            {
                if (loginTxtBox.Text == "" || passwordTxtBox.Password == "")
                {
                    MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else if (passwordTxtBox.Password.Length <= 3)
                {
                    MessageBox.Show("Слишком коротный пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    db.User.Add(new User() { login = loginTxtBox.Text, password = passwordTxtBox.Password, role = "Авторизированный клиент" });
                    db.SaveChanges();
                    MessageBox.Show("Вы успешно зарегистрировали профиль!", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                    UserWindow userWindow = new UserWindow();
                    userWindow.Show();
                    this.Close();
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вы успешно вошли под именем гостя!", "Успешно", MessageBoxButton.OK, MessageBoxImage.Information);
            UserWindow userWindow = new UserWindow();
            userWindow.Show();
            this.Close();
        }
    }
}
