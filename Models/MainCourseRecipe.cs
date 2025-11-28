using ChefBook.Services;

namespace ChefBook.Models
{
    public class MainCourseRecipe : Recipe
    {
        public string ProteinType { get; set; } // Chicken, Beef, Fish, Pork, etc.
        public bool RequiresMarination { get; set; }
        public int MarinationTime { get; set; }

        public MainCourseRecipe()
        {
            Category = "Main Course";
        }

        public override string GetSummary()
        {
            return $"[MAIN COURSE] {Name} - {ProteinType ?? "Various proteins"} {(RequiresMarination ? $"(Marinate {MarinationTime} min)" : "")}";
        }

        public override double CalculateTotalCost()
        {
            return PriceCalculator.CalculateRecipeCost(this);
        }

        public override string GetNutritionalInfo()
        {
            return $"Calories: {Calories} | High in protein | Protein type: {ProteinType ?? "Various"} | Servings: {Servings}";
        }

        public override void DisplayRecipe()
        {
            base.DisplayRecipe();
            Console.WriteLine($"Protein: {ProteinType ?? "Various"} | Marination: {(RequiresMarination ? $"{MarinationTime} min" : "Not required")}");
        }
    }
}

