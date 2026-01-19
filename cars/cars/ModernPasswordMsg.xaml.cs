using System.Windows;

namespace cars
{
    public partial class ModernPasswordMsg : Window
    {
        public string InputPassword { get; private set; } = null;

        public ModernPasswordMsg()
        {
            InitializeComponent();
            PassInput.Focus(); 
        }

        public static string Show(string message)
        {
            var win = new ModernPasswordMsg();
     
            win.ShowDialog();
            return win.InputPassword;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            InputPassword = PassInput.Password;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            InputPassword = null;
            this.Close();
        }
    }
}