using ChefBook.Interfaces;

namespace ChefBook.Models
{
    public abstract class Recipe : ICookable, IFileSerializable, IPriceable, ISearchable
    {
        private string _name;
        private int _cookingTime;
        private int _servings;
        private double _calories;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Recipe name cannot be empty");
                _name = value;
            }
        }

        public string Category { get; set; }

        public int CookingTime
        {
            get => _cookingTime;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Cooking time must be at least 1 minute");
                _cookingTime = value;
            }
        }

        public string Difficulty { get; set; }

        public List<string> Ingredients { get; set; }
        public List<string> Steps { get; set; }

        public int Servings
        {
            get => _servings;
            set
            {
                if (value < 1)
                    throw new ArgumentException("Servings must be at least 1");
                _servings = value;
            }
        }

        public double Calories
        {
            get => _calories;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Calories cannot be negative");
                _calories = value;
            }
        }

        public List<string> DietaryTags { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        protected Recipe()
        {
            Ingredients = new List<string>();
            Steps = new List<string>();
            DietaryTags = new List<string>();
            CreatedDate = DateTime.Now;
            ModifiedDate = DateTime.Now;
            Difficulty = "Medium";
            Servings = 2;
        }

        public List<string> GetIngredients() => Ingredients;
        public List<string> GetSteps() => Steps;

        public virtual void DisplayCookingInstructions()
        {
            Console.WriteLine($"\n=== {Name} ===");
            Console.WriteLine($"Cooking Time: {CookingTime} minutes | Difficulty: {Difficulty}");
            Console.WriteLine("\nIngredients:");
            for (int i = 0; i < Ingredients.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {Ingredients[i]}");
            }
            Console.WriteLine("\nInstructions:");
            for (int i = 0; i < Steps.Count; i++)
            {
                Console.WriteLine($"  Step {i + 1}: {Steps[i]}");
            }
        }

        public abstract double CalculateTotalCost();
        public abstract string GetSummary();
        public abstract string GetNutritionalInfo();

        public virtual void DisplayRecipe()
        {
            Console.WriteLine($"\n[{Category.ToUpper()}] {Name}");
            Console.WriteLine($"Time: {CookingTime} min | Difficulty: {Difficulty} | Servings: {Servings}");
            Console.WriteLine($"Calories: {Calories} | {GetSummary()}");
        }

        public virtual double GetEstimatedCost()
        {
            return CalculateTotalCost();
        }

        public bool MatchesKeyword(string keyword)
        {
            return Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                   Category.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                   DietaryTags.Any(tag => tag.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        public bool HasIngredient(string ingredient)
        {
            return Ingredients.Any(i => i.Contains(ingredient, StringComparison.OrdinalIgnoreCase));
        }

        public virtual string Serialize()
        {
            return $"{GetType().Name}|{Name}|{Category}|{CookingTime}|{Difficulty}|" +
                   $"{Servings}|{Calories}|" +
                   $"{string.Join(",", Ingredients)}|{string.Join(",", Steps)}|" +
                   $"{string.Join(",", DietaryTags)}|{CreatedDate:yyyy-MM-dd}|{ModifiedDate:yyyy-MM-dd}";
        }

        public virtual void Deserialize(string data)
        {
            var parts = data.Split('|');
            if (parts.Length >= 12)
            {
                Name = parts[1];
                Category = parts[2];
                CookingTime = int.Parse(parts[3]);
                Difficulty = parts[4];
                Servings = int.Parse(parts[5]);
                Calories = double.Parse(parts[6]);

                var hasLegacyFavoriteField = parts.Length >= 13;
                var ingredientIndex = hasLegacyFavoriteField ? 8 : 7;

                Ingredients = parts[ingredientIndex].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

                Steps = parts[ingredientIndex + 1].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                DietaryTags = parts[ingredientIndex + 2].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                CreatedDate = DateTime.Parse(parts[ingredientIndex + 3]);
                ModifiedDate = DateTime.Parse(parts[ingredientIndex + 4]);
            }
        }
    }
}

