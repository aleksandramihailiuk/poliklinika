using System.Windows;
using System.Windows.Controls;

namespace Polyclinic.PageDoctor
{
    public partial class PageAccountDoctor : Page
    {
        public PageAccountDoctor()
        {
            InitializeComponent();
        }

        private void BtnMyPatients_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageMyPatients());
        }

        private void BtnAddDiagnosis_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageAddDiagnosis());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageMain.PageLogin());
        }
    }
}