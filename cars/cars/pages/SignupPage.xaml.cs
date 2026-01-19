using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace cars.pages
{
    public partial class SignupPage : Page
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private void Signup_Click(object sender, RoutedEventArgs e)
        {
            string prenom = PrenomBox.Text.Trim();
            string nom = NomBox.Text.Trim();
            string cin = CinBox.Text.Trim();
            string pass = PassBox.Password;

            if (string.IsNullOrWhiteSpace(prenom) || string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(cin) || string.IsNullOrWhiteSpace(pass))
            {
                ModernMsg.Show("Veuillez remplir tous les champs.", "Attention", "warning");
                return;
            }

            UserService.RequestAccount(prenom, nom, cin, pass);

            ModernMsg.Show("Demande envoyée à l'administrateur.\nEn attente de validation.", "Succès", "info");

            AnimateBack();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            AnimateBack();
        }

        private void AnimateBack()
        {
         
            DoubleAnimation slideOut = new DoubleAnimation
            {
                To = 800,
                Duration = TimeSpan.FromSeconds(0.4),
                EasingFunction = new PowerEase { Power = 5, EasingMode = EasingMode.EaseIn }
            };

            slideOut.Completed += (s, _) =>
            {
                this.NavigationService.Navigate(new loginpage());
            };

            MainGrid.RenderTransform.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideOut);
        }
    }
}