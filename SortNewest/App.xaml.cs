namespace SortNewest;

public partial class App : Application
{
    private readonly MainPage _mainPage;

    public App(MainPage mainPage)
    {
        InitializeComponent();
        // The pages are always dark, so dialogs must not follow a light system theme.
        UserAppTheme = AppTheme.Dark;
        _mainPage = mainPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(_mainPage)
        {
            BarBackgroundColor = Color.FromArgb("#121212"),
            BarTextColor = Colors.White
        });
    }
}
