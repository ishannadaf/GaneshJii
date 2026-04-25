namespace GaneshJii.Views;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Logout", "Are you sure?", "Yes", "No");

        if (confirm)
        {
            // TODO: Clear session / token

            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}