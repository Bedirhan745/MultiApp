namespace Odev3.Pages;

public partial class AyarlarPage : ContentPage
{
    public AyarlarPage()
    {
        InitializeComponent();
        LoadTheme();
    }

    private void LoadTheme()
    {
        string theme = Preferences.Get("app_theme", "light");

        if (theme == "dark")
        {
            switchTema.IsToggled = true;
            lblTemaDurumu.Text = "Koyu Tema";
        }
        else
        {
            switchTema.IsToggled = false;
            lblTemaDurumu.Text = "Açık Tema";
        }
    }

    private void OnTemaSwitchToggled(object sender, ToggledEventArgs e)
    {
        if (e.Value)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
            Preferences.Set("app_theme", "dark");
            lblTemaDurumu.Text = "Koyu Tema";
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
            Preferences.Set("app_theme", "light");
            lblTemaDurumu.Text = "Açık Tema";
        }
    }
}
