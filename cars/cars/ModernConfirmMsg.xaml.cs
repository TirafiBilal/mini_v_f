using System.Windows;
using System.Windows.Media;

namespace cars
{
    public partial class ModernConfirmMsg : Window
    {
        private bool _result = false;

        public ModernConfirmMsg()
        {
            InitializeComponent();
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            _result = true;
            this.Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            _result = false;
            this.Close();
        }

        public static bool Show(string message, string title)
        {
            ModernConfirmMsg msg = new ModernConfirmMsg();
            msg.TitleText.Text = title;
            msg.MessageText.Text = message;

         

            msg.ShowDialog();
            return msg._result;
        }
    }
}