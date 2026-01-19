using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using cars;

namespace cars.pages
{
    public partial class AddCarPage : Page
    {
        private Utilisateur currentUser;
        private string selectedImagePath = null;

        public AddCarPage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;

      
            if (currentUser.Cin == "D123456") BtnAdmin.Visibility = Visibility.Visible;
            else BtnAdmin.Visibility = Visibility.Collapsed;
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.webp";
            if (openFileDialog.ShowDialog() == true)
            {
                selectedImagePath = openFileDialog.FileName;
                ImageStatusText.Text = System.IO.Path.GetFileName(selectedImagePath);
                ImageStatusText.Foreground = System.Windows.Media.Brushes.Green;
            }
        }

        private void AddCar_Click(object sender, RoutedEventArgs e)
        {
            string marque = MarqueBox.Text.Trim();
            string modele = ModeleBox.Text.Trim();
            string stockStr = StockBox.Text.Trim();
            string categorie = "";
            if (CatCombo.SelectedItem is ComboBoxItem item) categorie = item.Content.ToString();

            if (string.IsNullOrWhiteSpace(marque) || string.IsNullOrWhiteSpace(modele) || string.IsNullOrWhiteSpace(categorie))
            {
                ModernMsg.Show("Veuillez remplir tous les champs.", "Erreur", "warning");
                return;
            }

            if (!int.TryParse(stockStr, out int stock) || stock < 0)
            {
                ModernMsg.Show("Le stock doit être un nombre valide.", "Erreur", "error");
                return;
            }

            bool success = ServiceLocation.AjouterVoiture(marque, modele, categorie, stock, selectedImagePath);

            if (success)
            {
                ModernMsg.Show($"La {marque.ToUpper()} {modele.ToUpper()} a été ajoutée avec succès.", "Succès", "success");
                MarqueBox.Text = ""; ModeleBox.Text = ""; StockBox.Text = "1"; CatCombo.SelectedIndex = -1; selectedImagePath = null;
                ImageStatusText.Text = "Aucune image sélectionnée"; ImageStatusText.Foreground = System.Windows.Media.Brushes.Gray;
            }
            else
            {
                ModernMsg.Show("Erreur lors de l'enregistrement.", "Erreur", "error");
            }
        }

        private void Nav_Admin_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new AdminUsersPage(currentUser));
        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (this.NavigationService.CanGoBack) this.NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new categoriespage(currentUser));
        private void Nav_History_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new HistoriquePage(currentUser));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());
        private void Nav_Stats_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new StatsPage(currentUser));
    }
}