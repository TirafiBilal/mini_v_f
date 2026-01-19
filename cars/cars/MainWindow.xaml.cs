using System.Windows;
using cars.pages;

namespace cars
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ServiceLocation.Charger();

            MainFrame.Navigate(new loginpage());
        }
    }
}