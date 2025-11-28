using ChefBook.Services;

namespace ChefBook.Models
{
    public class DessertRecipe : Recipe
    {
        public string SweetnessLevel { get; set; } // Low, Medium, High
        public bool RequiresBaking { get; set; }

        public DessertRecipe()
        {
            Category = "Dessert";
            SweetnessLevel = "Medium";
        }

        public override string GetSummary()
        {
            return $"[DESSERT] {Name} - {SweetnessLevel} sweetness, {(RequiresBaking ? "Requires baking" : "No baking needed")}";
        }

        public override double CalculateTotalCost()
        {
            return PriceCalculator.CalculateRecipeCost(this);
        }

        public override string GetNutritionalInfo()
        {
            return $"Calories: {Calories} | High in sugar and carbs | Servings: {Servings}";
        }

        public override void DisplayRecipe()
        {
            base.DisplayRecipe();
            Console.WriteLine($"Sweetness: {SweetnessLevel} | Baking Required: {RequiresBaking}");
        }
    }
}

