namespace GaneshJii.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    private async void OnAddExpenseClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ExpensesPage));
    }

    private async void OnAddDonationClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(DonationsPage));
    }
}