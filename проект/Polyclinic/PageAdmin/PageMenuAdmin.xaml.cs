using System.Windows;
using System.Windows.Controls;

namespace Polyclinic.PageAdmin
{
    public partial class PageMenuAdmin : Page
    {
        public PageMenuAdmin()
        {
            InitializeComponent();
        }

        private void BtnQueries_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageQueries());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageMain.PageLogin());
        }
    }
}