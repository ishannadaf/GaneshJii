using Microsoft.Extensions.DependencyInjection;
using GaneshJii.Views;
namespace GaneshJii
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Navigate to Shell (Flyout menu app)
            Application.Current.MainPage = new AppShell();
        }

        //protected override Window CreateWindow(IActivationState? activationState)
        //{
        //    //return new Window(new AppShell());
        //    MainPage = new NavigationPage(new LoginPage());
        //}
    }
}