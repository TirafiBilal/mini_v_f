using System.Linq;
using System.Windows;
using System.Windows.Controls;
using cars;

namespace cars.pages
{
    public partial class AdminUsersPage : Page
    {
        private Utilisateur currentUser;

        public AdminUsersPage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void RefreshData()
        {
            var reqs = UserService.GetPendingRequests();
            RequestsList.ItemsSource = reqs;
            NoRequestsText.Visibility = reqs.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            EmployeesList.ItemsSource = UserService.GetAllEmployees();
        }

        private void Approve_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Utilisateur u) { UserService.ApproveUser(u); RefreshData(); }
        }

        private void Reject_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Utilisateur u) { if (ModernConfirmMsg.Show("Refuser?", "Confirm")) UserService.RejectUser(u); RefreshData(); }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Utilisateur u)
            {
                if (u.Nom == currentUser.Nom) { ModernMsg.Show("Impossible de se supprimer soi-même.", "Erreur", "error"); return; }
                if (ModernConfirmMsg.Show($"Supprimer {u.Nom} ?", "Attention")) { UserService.DeleteEmployee(u); RefreshData(); }
            }
        }


        private void Nav_Back_Click(object sender, RoutedEventArgs e) { if (NavigationService.CanGoBack) NavigationService.GoBack(); }
        private void Nav_Home_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new categoriespage(currentUser));
        private void Nav_History_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new HistoriquePage(currentUser));
        private void Nav_Stats_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new StatsPage(currentUser));
        private void Nav_AddCar_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new AddCarPage(currentUser));
        private void Nav_Logout_Click(object sender, RoutedEventArgs e) => NavigationService.Navigate(new loginpage());
    }
}