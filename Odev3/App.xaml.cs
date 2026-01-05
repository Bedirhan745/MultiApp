namespace Odev3
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new LoginPage());

            string theme = Preferences.Get("app_theme", "light");

            if (theme == "dark")
                UserAppTheme = AppTheme.Dark;
            else
                UserAppTheme = AppTheme.Light;

        }
    }
}
