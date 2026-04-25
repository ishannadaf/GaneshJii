namespace GaneshJii.Views;

public partial class AddExpensePage : ContentPage
{
    public AddExpensePage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Success", "Expense Saved", "OK");
        await Shell.Current.GoToAsync("..");
    }
}