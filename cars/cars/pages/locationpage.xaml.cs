using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using cars;

namespace cars.pages
{
    public partial class locationpage : Page
    {
        private Utilisateur currentUser;
        private Voiture currentCar;
        private categoriespage previousPage;

        public locationpage(Utilisateur user, Voiture voiture, categoriespage page)
        {
            InitializeComponent();
            currentUser = user;
            currentCar = voiture;
            previousPage = page;

            if (currentUser.Cin == "D123456") BtnAdmin.Visibility = Visibility.Visible;
            else BtnAdmin.Visibility = Visibility.Collapsed;

            LoadData();
        }

        private void LoadData()
        {
            catNom.Text = currentCar.Modele;
            catPrix.Text = $"{currentCar.Categorie.PrixParJour} MAD / Jour";
        }

        private void Louer_Click(object sender, RoutedEventArgs e)
        {
            string joursStr = joursTextBox.Text;
            string clientName = clientNameBox.Text;
            string clientCin = clientCinBox.Text;
            string clientPhone = clientPhoneBox.Text;

            if (string.IsNullOrWhiteSpace(joursStr) || string.IsNullOrWhiteSpace(clientName) ||
                string.IsNullOrWhiteSpace(clientCin) || string.IsNullOrWhiteSpace(clientPhone))
            {
                resultatText.Text = "Veuillez remplir tous les champs.";
                resultatText.Foreground = Brushes.Red;
                return;
            }

            if (int.TryParse(joursStr, out int jours) && jours > 0)
            {
                Utilisateur customer = new Utilisateur(clientCin, clientName) { Telephone = clientPhone };
                bool success = ServiceLocation.Louer(customer, currentCar, jours, currentUser);

                if (success)
                {
                    ModernMsg.Show($"Location validée pour {jours} jours.\nClient: {clientName}\nAgent: {currentUser.Nom}", "Succès", "success");
                    previousPage.RefreshUI();
                    this.NavigationService.GoBack();
                }
                else
                {
                    ModernMsg.Show("Stock épuisé !", "Erreur", "error");
                }
            }
            else
            {
                resultatText.Text = "Durée invalide.";
                resultatText.Foreground = Brushes.Red;
            }
        }

        private void Nav_Admin_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new AdminUsersPage(currentUser));
        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new categoriespage(currentUser));
        private void Nav_History_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new HistoriquePage(currentUser));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());
        private void Nav_AddCar_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new AddCarPage(currentUser));
        private void Nav_Stats_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new StatsPage(currentUser));
    }
}