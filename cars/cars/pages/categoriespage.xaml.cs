using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using cars;

namespace cars.pages
{
    public partial class categoriespage : Page
    {
        private Utilisateur currentUser;
        private int currentCategoryIndex = 0;

        public categoriespage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;

            if (currentUser.Cin == "D123456")
                BtnAdmin.Visibility = Visibility.Visible;
            else
                BtnAdmin.Visibility = Visibility.Collapsed;

            ServiceLocation.Charger();
            UpdateUI();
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
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => UpdateUI();
        private void Nav_History_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new HistoriquePage(currentUser));
        private void Nav_Stats_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new StatsPage(currentUser));
        private void Nav_AddCar_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new AddCarPage(currentUser));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => this.NavigationService.Navigate(new loginpage());

        // --- LOGIC ---
        private void Eco_Click(object sender, RoutedEventArgs e) => SelectCategory(0);
        private void Classic_Click(object sender, RoutedEventArgs e) => SelectCategory(1);
        private void Premium_Click(object sender, RoutedEventArgs e) => SelectCategory(2);

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            currentCategoryIndex--;
            if (currentCategoryIndex < 0) currentCategoryIndex = 2;
            UpdateCarousel();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            currentCategoryIndex++;
            if (currentCategoryIndex > 2) currentCategoryIndex = 0;
            UpdateCarousel();
        }

        private void SelectCategory(int index)
        {
            currentCategoryIndex = index;
            UpdateCarousel();
        }

        public void RefreshUI() => UpdateUI();

        private void UpdateUI()
        {
            UpdateCarousel();
            UpdateAvailabilityCounts();
        }

        private void UpdateCarousel()
        {
            btnEco.Visibility = Visibility.Collapsed;
            btnClassic.Visibility = Visibility.Collapsed;
            btnPremium.Visibility = Visibility.Collapsed;

            Button selectedBtn = null;
            string categoryName = "";

            if (currentCategoryIndex == 0) { selectedBtn = btnEco; categoryName = "Economique"; }
            else if (currentCategoryIndex == 1) { selectedBtn = btnClassic; categoryName = "Classique"; }
            else { selectedBtn = btnPremium; categoryName = "Premium"; }

            if (selectedBtn != null)
            {
                selectedBtn.Visibility = Visibility.Visible;
                DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.4));
                selectedBtn.BeginAnimation(UIElement.OpacityProperty, fadeIn);
                LoadCarsForCategory(categoryName);
            }
        }

        private void LoadCarsForCategory(string categoryName)
        {
            var category = ServiceLocation.Categories.FirstOrDefault(c => c.Nom == categoryName);
            if (category != null)
            {
                CarsListView.ItemsSource = null;
                CarsListView.ItemsSource = category.ListeVoitures;
            }
        }

        private void UpdateAvailabilityCounts()
        {
            ecoDispo.Text = $"{GetStock("Economique")} Dispo";
            classicDispo.Text = $"{GetStock("Classique")} Dispo";
            premiumDispo.Text = $"{GetStock("Premium")} Dispo";
        }

        private int GetStock(string catName)
        {
            var cat = ServiceLocation.Categories.FirstOrDefault(c => c.Nom == catName);
            return cat != null ? cat.ListeVoitures.Sum(v => v.Disponible) : 0;
        }

        private void ListView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0)
            {
                MainScrollViewer.ScrollToVerticalOffset(MainScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }

        private void RentSpecificCar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Voiture voiture)
            {
                this.NavigationService.Navigate(new locationpage(currentUser, voiture, this));
            }
        }
    }
}