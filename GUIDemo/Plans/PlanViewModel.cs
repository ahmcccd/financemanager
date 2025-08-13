namespace GUIDemo.Plans;

public class PlanViewModel
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public Color BackgroundColor { get; set; } = Colors.White;

    public PlanViewModel(Plan plan)
    {
        if (plan == null) throw new ArgumentNullException(nameof(plan));

        Name = plan.Name;
        Category = plan.Category;
        Price = plan.Price;
        BackgroundColor = plan.IsCompleted ? Colors.LightGray : Colors.White;
    }
}
