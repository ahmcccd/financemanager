namespace GUIDemo;

public partial class Anzeigen : ContentPage
{
    public Anzeigen()
    {
        InitializeComponent();
    }

    // Switch Event Handler: Toggle Notifications
    private void OnNotificationsToggled(object sender, ToggledEventArgs e)
    {
        if (e.Value)
        {
            DisplayAlert("Notifications Enabled", "You will now receive notifications.", "OK");
        }
        else
        {
            DisplayAlert("Notifications Disabled", "You will no longer receive notifications.", "OK");
        }

        Console.WriteLine($"Notifications toggled: {e.Value}");
    }

    private async void NavigateToProfile(object sender, EventArgs e)
    {
        // Navigation zur ProfilePage
        await Shell.Current.GoToAsync("ListViewDemo");
    }

    private async void NavigateToOverview(object sender, EventArgs e)
    {
        // Navigation zur OverviewPage
        await Shell.Current.GoToAsync("GridDemo");
    }

    private async void NavigateToPlans(object sender, EventArgs e)
    {
        // Navigation zur PlansPage
        await Shell.Current.GoToAsync("WerteSetzen");
    }

    private async void NavigateToSettings(object sender, EventArgs e)
    {
        // Navigation zur SettingsPage
        await Shell.Current.GoToAsync("Anzeigen");
    }
}
