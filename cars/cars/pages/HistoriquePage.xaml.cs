using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using cars;

namespace cars.pages
{
    public partial class HistoriquePage : Page
    {
        private Utilisateur currentUser;

        public HistoriquePage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;

            if (currentUser.Cin == "D123456")
                BtnAdmin.Visibility = Visibility.Visible;
            else
                BtnAdmin.Visibility = Visibility.Collapsed;

            LoadAllData();
        }

        private void LoadAllData()
        {
            List<Location> allRentals = ServiceLocation.GetAllRentalsHistory();

            var activeRentals = allRentals
                                .Where(x => !x.EstRetournee)
                                .OrderByDescending(x => x.DateLocation)
                                .ToList();

            HistoryList.ItemsSource = activeRentals;
        }

        private void ReturnCar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Location loc = btn.Tag as Location;

            if (loc != null)
            {
               
                bool confirm = ModernConfirmMsg.Show($"Confirmer le retour de la {loc.Voiture.Modele} ?", "Retour Client");
                if (!confirm) return;

          
                decimal prixTotal = ServiceLocation.Retourner(loc);

                ModernMsg.Show($"Retour validé.\nMontant à payer : {prixTotal} MAD", "Succès", "success");

                LoadAllData();
            }
        }

       
        private void Nav_Admin_Click(object sender, RoutedEventArgs e)
        {
            string pass = ModernPasswordMsg.Show("Confirmez identité Admin");
            if (pass == "bilal123")
            {
                this.NavigationService.Navigate(new AdminUsersPage(currentUser));
            }
            else if (pass != null)
            {
                ModernMsg.Show("Mot de passe incorrect.", "Erreur", "error");
            }
        }

        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new categoriespage(currentUser));
        private void Nav_History_Click(object sender, RoutedEventArgs e) => LoadAllData();
        private void Nav_Stats_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new StatsPage(currentUser));
        private void Nav_AddCar_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new AddCarPage(currentUser));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());
    }
}