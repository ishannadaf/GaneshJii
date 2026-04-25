using System;

namespace GaneshJii.Views;

public partial class AddDonationPage : ContentPage
{
    private string selectedPaymentType = "Online";

    public AddDonationPage()
    {
        InitializeComponent();

        // Default user (later from login session)
        ReceivedByEntry.Text = "Ganesh (Admin)";
    }

    private void OnPaymentTypeClicked(object sender, EventArgs e)
    {
        // Reset styles
        OnlineBtn.BackgroundColor = Color.FromArgb("#EFE6DB");
        CashBtn.BackgroundColor = Color.FromArgb("#EFE6DB");

        if (sender == OnlineBtn)
        {
            selectedPaymentType = "Online";
            OnlineBtn.BackgroundColor = Color.FromArgb("#F3C969");
        }
        else
        {
            selectedPaymentType = "Cash";
            CashBtn.BackgroundColor = Color.FromArgb("#F3C969");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(DonorNameEntry.Text))
        {
            await DisplayAlert("Error", "Enter donor name", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(AmountEntry.Text))
        {
            await DisplayAlert("Error", "Enter amount", "OK");
            return;
        }

        // TODO: Save to API / SQLite

        await DisplayAlert("Success", "Donation Saved", "OK");

        await Shell.Current.GoToAsync("..");
    }
}