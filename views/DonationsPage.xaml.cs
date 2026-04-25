namespace GaneshJii.Views;

public partial class DonationsPage : ContentPage
{
    public DonationsPage()
    {
        InitializeComponent();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddDonationPage));
    }
}