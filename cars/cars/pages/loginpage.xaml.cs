using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace cars.pages
{
    public partial class loginpage : Page
    {
        public loginpage() { InitializeComponent(); }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string cin = CinBox.Text;
            string pass = PassBox.Password;

            if (string.IsNullOrWhiteSpace(cin) || string.IsNullOrWhiteSpace(pass))
            {
                ModernMsg.Show("Veuillez entrer votre CIN et Mot de passe.", "Erreur", "warning");
                return;
            }

            if (UserService.AuthenticateUser(cin, pass, out Utilisateur user))
            {
                
                ModernMsg.Show($"BIENVENUE {user.Prenom.ToUpper()} {user.Nom.ToUpper()}", "Connexion", "success");

                this.NavigationService.Navigate(new categoriespage(user));
            }
            else
            {
                ModernMsg.Show("CIN ou Mot de passe incorrect.", "Erreur", "error");
            }
        }

        private void GoToSignup_Click(object sender, RoutedEventArgs e)
        {
            DoubleAnimation slideOut = new DoubleAnimation
            {
                To = -800,
                Duration = TimeSpan.FromSeconds(0.4),
                EasingFunction = new PowerEase { Power = 5, EasingMode = EasingMode.EaseIn }
            };
            slideOut.Completed += (s, _) => { this.NavigationService.Navigate(new SignupPage()); };
            PageSlide.BeginAnimation(System.Windows.Media.TranslateTransform.XProperty, slideOut);
        }
    }
}