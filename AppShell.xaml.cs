using GaneshJii.Views;

namespace GaneshJii
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(SignupPage), typeof(SignupPage));
            Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
            Routing.RegisterRoute(nameof(DonationsPage), typeof(DonationsPage));
            Routing.RegisterRoute(nameof(AddDonationPage), typeof(AddDonationPage));
            Routing.RegisterRoute(nameof(ExpensesPage), typeof(ExpensesPage));
            Routing.RegisterRoute(nameof(AddExpensePage), typeof(AddExpensePage));
            Routing.RegisterRoute(nameof(ReportsPage), typeof(ReportsPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
            Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Logout", "Are you sure?", "Yes", "No");
            if (!confirm) return;

            // Clear session
            Preferences.Clear();

            // Navigate safely inside Shell
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
