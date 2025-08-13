using System.Collections.ObjectModel;
using System.Text.Json;

namespace GUIDemo;

public partial class WerteSetzen : ContentPage
{
    public ObservableCollection<Plan> Plans { get; set; }

    public WerteSetzen()
    {
        InitializeComponent();

        Plans = LoadPlansFromPreferences();
        var plansListView = this.FindByName<CollectionView>("PlansListView");
        if (plansListView != null)
        {
            plansListView.ItemsSource = Plans;
        }
    }

    private void OnMarkAsCompletedOrUndo(object sender, EventArgs e)
    {
        var button = sender as Button;
        var plan = button?.CommandParameter as Plan;

        if (plan != null)
        {
            // Toggle the completion state
            plan.IsCompleted = !plan.IsCompleted;

            // Save changes to preferences
            SavePlansToPreferences();

            // Refresh the CollectionView
            PlansListView.ItemsSource = null;
            PlansListView.ItemsSource = Plans;
        }
    }

    private void SavePlansToPreferences()
    {
        string json = JsonSerializer.Serialize(Plans);
        Preferences.Set("SavedPlans", json);
    }

    private ObservableCollection<Plan> LoadPlansFromPreferences()
    {
        string json = Preferences.Get("SavedPlans", string.Empty);
        return string.IsNullOrWhiteSpace(json) ? new ObservableCollection<Plan>() : JsonSerializer.Deserialize<ObservableCollection<Plan>>(json);
    }

    private void OnMarkAsCompleted(object sender, EventArgs e)
    {
        var button = sender as Button;
        var plan = button?.CommandParameter as Plan;

        if (plan != null)
        {
            plan.IsCompleted = true;
            SavePlansToPreferences();

            var plansListView = this.FindByName<CollectionView>("PlansListView");
            if (plansListView != null)
            {
                plansListView.ItemsSource = null;
                plansListView.ItemsSource = Plans;
            }
        }
    }
    private async void OnAddPlanClicked(object sender, EventArgs e)
    {
        // Fordert den Benutzer auf, Name, Kategorie und Preis des Plans einzugeben
        string name = await DisplayPromptAsync("Add Plan", "Enter the name of the item:");
        string category = await DisplayPromptAsync("Add Plan", "Enter the category of the item:");
        string priceInput = await DisplayPromptAsync("Add Plan", "Enter the price of the item:");

        // Validierung der Eingaben
        if (!string.IsNullOrWhiteSpace(name) &&
            !string.IsNullOrWhiteSpace(category) &&
            decimal.TryParse(priceInput, out decimal price))
        {
            // Fügt einen neuen Plan zur Liste hinzu
            Plans.Add(new Plan { Name = name, Category = category, Price = price });

            // Speichert die aktualisierte Liste in den Preferences
            SavePlansToPreferences();

            // Aktualisiert die CollectionView
            var plansListView = this.FindByName<CollectionView>("PlansListView");
            if (plansListView != null)
            {
                plansListView.ItemsSource = null;
                plansListView.ItemsSource = Plans;
            }
        }
        else
        {
            // Zeigt eine Fehlermeldung an, wenn die Eingaben ungültig sind
            await DisplayAlert("Invalid Input", "Please enter valid details for the plan.", "OK");
        }
    }

    private void OnDeletePlan(object sender, EventArgs e)
    {
        var button = sender as Button;
        var plan = button?.CommandParameter as Plan;

        if (plan != null)
        {
            Plans.Remove(plan);
            SavePlansToPreferences();

            var plansListView = this.FindByName<CollectionView>("PlansListView");
            if (plansListView != null)
            {
                plansListView.ItemsSource = null;
                plansListView.ItemsSource = Plans;
            }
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
