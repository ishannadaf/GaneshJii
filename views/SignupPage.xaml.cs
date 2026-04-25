using System;
using Microsoft.Maui.Controls;

namespace GaneshJii.Views;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    private async void OnSendOtpClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(WhatsappEntry.Text))
        {
            await DisplayAlert("Error", "Enter WhatsApp number", "OK");
            return;
        }

        await DisplayAlert("OTP", "OTP Sent Successfully", "OK");
    }

    private async void OnSignupClicked(object sender, EventArgs e)
    {
        if (!TermsCheckBox.IsChecked)
        {
            await DisplayAlert("Error", "Accept Terms & Conditions", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(MandalNameEntry.Text))
        {
            await DisplayAlert("Error", "Enter Mandal Name", "OK");
            return;
        }

        await DisplayAlert("Success", "Account Created", "OK");

        await Shell.Current.GoToAsync("..");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}