using System.Windows;
using System.Windows.Media;

namespace cars
{
    public partial class ModernMsg : Window
    {
        public ModernMsg()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public static void Show(string message, string title, string type)
        {
            ModernMsg msg = new ModernMsg();
            msg.TitleText.Text = title;
            msg.MessageText.Text = message;

            Color bg;
            switch (type.ToLower())
            {
                case "error":
                    bg = (Color)ColorConverter.ConvertFromString("#FF4B4B"); 
                    break;
                case "success":
                    bg = (Color)ColorConverter.ConvertFromString("#2ecc71");
                    break;
                case "warning":
                    bg = (Color)ColorConverter.ConvertFromString("#f39c12"); 
                    break;
                default:
                    bg = (Color)ColorConverter.ConvertFromString("#2575FC"); 
                    break;
            }

  
            if (msg.TitleText.Parent is System.Windows.Controls.Border headerBorder)
            {
                headerBorder.Background = new SolidColorBrush(bg);
            }

            msg.ShowDialog();
        }
    }
}