using Microsoft.Maui;
using System.Text.RegularExpressions;

namespace GUIDemo;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        Shell.SetFlyoutBehavior(this, FlyoutBehavior.Disabled);
        NameEntry.TextChanged += OnInputChanged;
        PasswordEntry.TextChanged += OnInputChanged;
    }

    private void OnInputChanged(object sender, TextChangedEventArgs e)
    {
        // Name: Nur Buchstaben
        bool isNameValid = Regex.IsMatch(NameEntry.Text ?? "", @"^[a-zA-Z]+$");
        // Passwort: Nur Zahlen
        bool isPasswordValid = Regex.IsMatch(PasswordEntry.Text ?? "", @"^\d+$");

        // Validierungslabels anzeigen
        NameValidation.IsVisible = !isNameValid;
        PasswordValidation.IsVisible = !isPasswordValid;

        // Farben ändern: Grün, wenn gültig; Rot, wenn ungültig
        NameEntry.BackgroundColor = isNameValid ? Colors.LightGreen : Colors.LightPink;
        PasswordEntry.BackgroundColor = isPasswordValid ? Colors.LightGreen : Colors.LightPink;

        // Weiter-Button nur aktivieren, wenn beide Felder valide sind
        TexteBearbeiten.IsEnabled = isNameValid && isPasswordValid;
    }

    private async void TexteBearbeiten_Clicked(object sender, EventArgs e)
    {
        // Name und Passwort speichern
        Preferences.Set("SavedName", NameEntry.Text);
        Preferences.Set("SavedPassword", PasswordEntry.Text);

        // Weiter zur nächsten Seite
        await Shell.Current.GoToAsync("TexteBearbeiten");
    }

}

/*
   private async void Anzeigen_Clicked(object sender, EventArgs e)
   {
       // WICHTIG: Damit die Navigation so funktioniert müssen die Namen in der Datei AppShell.xaml.cs registriert werden!
       await Shell.Current.GoToAsync("Anzeigen");
   }

   private async void StackLayout_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("StackLayoutDemo");
   }

   private async void AbsolutesLayout_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("AbsoluteLayoutDemo");
   }

   private async void GridDemo_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("GridDemo");
   }

   private async void FlexLayoutInteractiv_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("FlexLayoutInteractive");
   }

   private async void CollectionViewDemo_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("CollectionViewDemo");
   }

   private async void ListViewDemo_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("ListViewDemo");
   }

   private async void CarouselViewDemo_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("CarouselViewDemo");
   }
   private async void BefehleAusfuhren_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("BefehleAusfuehren");
   }

   private async void WerteSetzen_Clicked(object sender, EventArgs e)
   {
       await Shell.Current.GoToAsync("WerteSetzen");
   }

}

*/
