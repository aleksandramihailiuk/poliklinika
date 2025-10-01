using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using Polyclinic.PageMain;

namespace Polyclinic.PageMain
{
    public partial class PageLogin : Page
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Polyclinic;Integrated Security=True";

        public PageLogin()
        {
            InitializeComponent();
            AppConnect.mode1Odb = new AcademyWsrEntities();

        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TbLogin.Text.Trim();
            string password = PbPassword.Password.Trim();

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    var command = new SqlCommand("SELECT Name, IDRole FROM [User] WHERE Login = @login AND Password = @password", connection);
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string userName = reader["Name"].ToString();
                            int roleId = (int)reader["IDRole"];

                            if (roleId == 1)
                            {
                                MessageBox.Show($"Здравствуйте, Администратор {userName}!", "Успех");
                                MainWindow.frameMain.Navigate(new PageAdmin.PageMenuAdmin());
                            }
                            else if (roleId == 2)
                            {
                                MessageBox.Show($"Здравствуйте, Врач {userName}!", "Успех");
                                MainWindow.frameMain.Navigate(new PageDoctor.PageAccountDoctor());
                            }
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль!", "Ошибка");
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageMain.PageCreateAcc());
        }
    }
}