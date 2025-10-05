namespace RecipeApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Use NavigationPage for stack navigation
        MainPage = new NavigationPage(new MainPage());
    }
}
