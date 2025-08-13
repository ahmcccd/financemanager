namespace GUIDemo;

public partial class TexteBearbeiten : ContentPage
{
    public TexteBearbeiten()
    {
        InitializeComponent();
        Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);

    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Abrufen der gespeicherten Daten
        string savedName = Preferences.Get("SavedName", string.Empty);
        string savedPassword = Preferences.Get("SavedPassword", string.Empty);

        // Validierung des eingegebenen Namens und Passworts
        if (NameEntry.Text == savedName && PasswordEntry.Text == savedPassword)
        {
            await DisplayAlert("Erfolg", "Login erfolgreich!", "OK");

            // Navigation zur bestehenden ListViewDemo-Seite
            await Shell.Current.GoToAsync("ListViewDemo");
        }
        else
        {
            await DisplayAlert("Fehler", "Ungültiger Name oder Passwort!", "OK");
        }
    }
}