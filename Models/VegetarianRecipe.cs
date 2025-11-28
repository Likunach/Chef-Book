using ChefBook.Services;

namespace ChefBook.Models
{
    public class VegetarianRecipe : Recipe
    {
        public bool IsVegan { get; set; }
        public string ProteinSource { get; set; }

        public VegetarianRecipe()
        {
            Category = "Vegetarian";
            DietaryTags.Add("Vegetarian");
        }

        public override string GetSummary()
        {
            return $"[VEGETARIAN] {Name} - {(IsVegan ? "Vegan" : "Vegetarian")} | Protein: {ProteinSource ?? "Various"}";
        }

        public override double CalculateTotalCost()
        {
            return PriceCalculator.CalculateRecipeCost(this);
        }

        public override string GetNutritionalInfo()
        {
            return $"Calories: {Calories} | High in fiber | Protein source: {ProteinSource ?? "Various"} | Servings: {Servings}";
        }

        public override void DisplayRecipe()
        {
            base.DisplayRecipe();
            Console.WriteLine($"Vegan: {IsVegan} | Protein Source: {ProteinSource ?? "Various"}");
        }
    }
}

