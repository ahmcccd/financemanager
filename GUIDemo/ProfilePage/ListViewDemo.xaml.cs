using Microsoft.Maui.Controls;

namespace GUIDemo;

public partial class ListViewDemo : ContentPage
{
    public ListViewDemo()
    {
        InitializeComponent();
        LoadSavedName();
    }

    private void LoadSavedName()
    {
        // Lade den gespeicherten Namen aus den Preferences
        string savedName = Preferences.Get("SavedName", "Unknown");

        // Suche das Label mit FindByName und setze den Text
        var usernameLabel = this.FindByName<Label>("UsernameLabel");
        if (usernameLabel != null)
        {
            usernameLabel.Text = savedName;
        }
        else
        {
            Console.WriteLine("UsernameLabel konnte nicht gefunden werden.");
        }
        var welcomeLabel = this.FindByName<Label>("WelcomeLabel");
        if (welcomeLabel != null)
        {
            welcomeLabel.Text = $"Welcome back, {savedName}";
        }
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
        // Navigation zur OverviewPage
        await Shell.Current.GoToAsync("Anzeigen");
    }
}
