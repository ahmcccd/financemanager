using System.Collections.ObjectModel;
using System.Text.Json;
using GUIDemo.Plans;

namespace GUIDemo;

public partial class GridDemo : ContentPage
{
    public ObservableCollection<PlanViewModel> Plans { get; set; } = new();

    public GridDemo()
    {
        InitializeComponent();

        // Lade und initialisiere die Pläne
        LoadPlans();

        // Binde die Pläne an die CollectionView
        var plansCollectionView = this.FindByName<CollectionView>("PlansCollectionView");
        if (plansCollectionView != null)
        {
            plansCollectionView.ItemsSource = Plans;
        }
    }

    private void LoadPlans()
    {
        string json = Preferences.Get("SavedPlans", string.Empty);
        var allPlans = string.IsNullOrWhiteSpace(json)
            ? new ObservableCollection<Plan>()
            : JsonSerializer.Deserialize<ObservableCollection<Plan>>(json);

        Plans.Clear();
        foreach (var plan in allPlans.Where(p => !p.IsCompleted))
        {
            Plans.Add(new PlanViewModel(plan));
        }
    }

    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        // Aktualisiere das Label mit dem aktuellen Wert des Sliders
        var budgetLabel = this.FindByName<Label>("BudgetLabel");
        if (budgetLabel != null)
        {
            budgetLabel.Text = $"Selected Budget: {e.NewValue:C}";
        }
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        // Erhalte den aktuellen Budgetwert vom Slider
        var slider = this.FindByName<Slider>("BudgetSlider");
        if (slider != null)
        {
            double budget = slider.Value;

            // Aktualisiere die Hintergrundfarben der Pläne basierend auf dem Budget
            foreach (var plan in Plans)
            {
                plan.BackgroundColor = plan.Price <= (decimal)budget ? Colors.LightGreen : Colors.LightPink;
            }

            // Aktualisiere die CollectionView
            var plansCollectionView = this.FindByName<CollectionView>("PlansCollectionView");
            if (plansCollectionView != null)
            {
                plansCollectionView.ItemsSource = null;
                plansCollectionView.ItemsSource = Plans;
            }
        }
        else
        {
            await DisplayAlert("Error", "Budget slider is missing.", "OK");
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
        // Navigation zur SettingsPage
        await Shell.Current.GoToAsync("Anzeigen");
    }
}
