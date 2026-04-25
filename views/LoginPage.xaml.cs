using System;
using Microsoft.Maui.Controls;

namespace GaneshJii.Views;

public partial class LoginPage : ContentPage
{
    private int countdown = 45;
    private bool isTimerRunning = false;

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnSendOtpClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(MobileEntry.Text))
        {
            await DisplayAlert("Error", "Enter mobile number", "OK");
            return;
        }

        await DisplayAlert("OTP", "OTP Sent Successfully", "OK");

        StartTimer();
    }

    private async void OnSignupClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(SignupPage));
    }
    private void StartTimer()
    {
        if (isTimerRunning) return;

        isTimerRunning = true;
        countdown = 45;

        Device.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            countdown--;
            ResendLabel.Text = $"Resend in 0:{countdown:D2}";

            if (countdown <= 0)
            {
                ResendLabel.Text = "Resend OTP";
                isTimerRunning = false;
                return false;
            }

            return true;
        });
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        //await DisplayAlert("Login", "Login Clicked", "OK");
        await Shell.Current.GoToAsync("//DashboardPage");
    }
}