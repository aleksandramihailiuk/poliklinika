using Polyclinic.ApplicationData;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace Polyclinic.PageMain
{
    public partial class PageCreateAcc : Page
    {
        public PageCreateAcc()
        {
            InitializeComponent();
        }

        private void PbPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (TbPassword.Text == PbPassword.Password && PbPassword.Password.Length > 0)
            {
                BtnCreate.IsEnabled = true;
                PbPassword.Background = System.Windows.Media.Brushes.LightGreen;
            }
            else
            {
                BtnCreate.IsEnabled = false;
                PbPassword.Background = System.Windows.Media.Brushes.LightCoral;
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageLogin());
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (Model1.GetContext().User.Count(x => x.Login == TbLogin.Text) > 0)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка");
                return;
            }

            try
            {
                User userObj = new User()
                {
                    Name = TbName.Text,
                    Login = TbLogin.Text,
                    Password = TbPassword.Text,
                    IDRole = 2 // Роль врача
                };

                Model1.GetContext().User.Add(userObj);
                Model1.GetContext().SaveChanges();
                MessageBox.Show("Аккаунт успешно создан!", "Успех");
                MainWindow.frameMain.Navigate(new PageLogin());
            }
            catch
            {
                MessageBox.Show("Ошибка при создании аккаунта!", "Ошибка");
            }
        }
    }
}