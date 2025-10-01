using System.Windows;
using System.Windows.Controls;

namespace Polyclinic
{
    public partial class MainWindow : Window
    {
        public static Frame frameMain;

        public MainWindow()
        {
            InitializeComponent();
            frameMain = FrmMain;
            FrmMain.Navigate(new PageMain.PageLogin());
        }
    }
}