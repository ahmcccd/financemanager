public class Plan
{
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
    public bool IsCompleted { get; set; } = false;

    public Color BackgroundColor => IsCompleted ? Colors.LightGray : Colors.White;

    public Plan() { }

    public Plan(Plan plan)
    {
        Name = plan.Name;
        Category = plan.Category;
        Price = plan.Price;
        IsCompleted = plan.IsCompleted;
    }
}
