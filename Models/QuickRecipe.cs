using ChefBook.Services;

namespace ChefBook.Models
{
    public class QuickRecipe : Recipe
    {
        public int PrepTime { get; set; }
        public bool OnePotMeal { get; set; }

        public QuickRecipe()
        {
            Category = "Quick";
            Difficulty = "Easy";
        }

        public override string GetSummary()
        {
            return $"[QUICK] {Name} - Ready in {CookingTime} min! {(OnePotMeal ? "One-pot meal" : "")}";
        }

        public override double CalculateTotalCost()
        {
            return PriceCalculator.CalculateRecipeCost(this);
        }

        public override string GetNutritionalInfo()
        {
            return $"Calories: {Calories} | Quick and easy | Prep time: {PrepTime} min | Servings: {Servings}";
        }

        public override void DisplayRecipe()
        {
            base.DisplayRecipe();
            Console.WriteLine($"Prep Time: {PrepTime} min | One-Pot: {OnePotMeal}");
        }
    }
}

