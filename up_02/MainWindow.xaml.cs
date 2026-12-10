using System.Windows;
using System.Windows.Controls;
using up_02.Pages;

namespace up_02
{
    public partial class MainWindow : System.Windows.Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new LoginPage());
        }
    }
}