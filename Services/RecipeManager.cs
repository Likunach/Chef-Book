using ChefBook.Models;

namespace ChefBook.Services
{
    public class RecipeManager
    {
        private List<Recipe> _recipes;
        private readonly FileService _fileService;

        public RecipeManager(FileService fileService)
        {
            _fileService = fileService;
            _recipes = _fileService.LoadRecipes();
        }

        public void AddRecipe(Recipe recipe)
        {
            if (recipe == null)
                throw new ArgumentNullException(nameof(recipe));

            _recipes.Add(recipe);
            _fileService.SaveRecipes(_recipes);
        }

        public List<Recipe> GetAllRecipes()
        {
            return _recipes.ToList();
        }

        public Recipe GetRecipeByName(string name)
        {
            return _recipes.FirstOrDefault(r =>
                r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public List<Recipe> GetRecipesByCategory(string category)
        {
            return _recipes
                .Where(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Recipe> GetRecipesByDifficulty(string difficulty)
        {
            return _recipes
                .Where(r => r.Difficulty.Equals(difficulty, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Recipe> GetQuickRecipes(int maxMinutes = 30)
        {
            return _recipes
                .Where(r => r.CookingTime <= maxMinutes)
                .OrderBy(r => r.CookingTime)
                .ToList();
        }

        public void UpdateRecipe(string oldName, Recipe updatedRecipe)
        {
            var existingRecipe = GetRecipeByName(oldName);
            if (existingRecipe == null)
            {
                Console.WriteLine($"Recipe '{oldName}' not found.");
                return;
            }

            var index = _recipes.IndexOf(existingRecipe);
            updatedRecipe.ModifiedDate = DateTime.Now;
            _recipes[index] = updatedRecipe;
            _fileService.SaveRecipes(_recipes);
        }

        public void DeleteRecipe(string name)
        {
            var recipe = GetRecipeByName(name);
            if (recipe == null)
            {
                Console.WriteLine($"Recipe '{name}' not found.");
                return;
            }

            _recipes.Remove(recipe);
            _fileService.SaveRecipes(_recipes);
        }


        public List<Recipe> SearchByKeyword(string keyword)
        {
            return _recipes
                .Where(r => r.MatchesKeyword(keyword))
                .ToList();
        }

        public List<Recipe> SearchByIngredient(string ingredient)
        {
            return _recipes
                .Where(r => r.HasIngredient(ingredient))
                .ToList();
        }

        public List<Recipe> FilterByDietaryTags(List<string> tags)
        {
            return _recipes
                .Where(r => tags.All(tag => r.DietaryTags.Contains(tag, StringComparer.OrdinalIgnoreCase)))
                .ToList();
        }

        public List<Recipe> FilterByAllergies(HashSet<string> allergies)
        {
            return _recipes
                .Where(r => !r.Ingredients.Any(ingredient =>
                    allergies.Any(allergy => ingredient.Contains(allergy, StringComparison.OrdinalIgnoreCase))))
                .ToList();
        }

        public List<Recipe> FilterByTimeAndDifficulty(int maxTime, string difficulty)
        {
            return _recipes
                .Where(r => r.CookingTime <= maxTime &&
                           r.Difficulty.Equals(difficulty, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }


        public List<Recipe> SortByTime(bool ascending = true)
        {
            return ascending
                ? _recipes.OrderBy(r => r.CookingTime).ToList()
                : _recipes.OrderByDescending(r => r.CookingTime).ToList();
        }

        public List<Recipe> SortByDifficulty()
        {
            var difficultyOrder = new Dictionary<string, int>
            {
                { "Easy", 1 },
                { "Medium", 2 },
                { "Hard", 3 }
            };

            return _recipes
                .OrderBy(r => difficultyOrder.ContainsKey(r.Difficulty) ? difficultyOrder[r.Difficulty] : 99)
                .ToList();
        }

        public List<Recipe> SortByCalories(bool ascending = true)
        {
            return ascending
                ? _recipes.OrderBy(r => r.Calories).ToList()
                : _recipes.OrderByDescending(r => r.Calories).ToList();
        }

        public List<Recipe> SortByCategory()
        {
            return _recipes
                .OrderBy(r => r.Category)
                .ThenBy(r => r.Name)
                .ToList();
        }

        public double GetAverageCookingTime()
        {
            return _recipes.Any() ? _recipes.Average(r => r.CookingTime) : 0;
        }

        public Dictionary<string, int> GetCategoryDistribution()
        {
            return _recipes
                .GroupBy(r => r.Category)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Dictionary<string, int> GetDifficultyDistribution()
        {
            return _recipes
                .GroupBy(r => r.Difficulty)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Recipe GetMostExpensiveRecipe()
        {
            return _recipes
                .OrderByDescending(r => r.CalculateTotalCost())
                .FirstOrDefault();
        }

        public Recipe GetHealthiestRecipe()
        {
            return _recipes
                .OrderBy(r => r.Calories)
                .FirstOrDefault();
        }

        public int ImportRecipes(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Import file not found: {filePath}");
                return 0;
            }

            var lines = File.ReadAllLines(filePath);
            var imported = 0;

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    var recipe = DeserializeRecipe(line);
                    if (recipe == null)
                        continue;

                    if (RecipeExists(recipe.Name))
                    {
                        Console.WriteLine($"Skipped duplicate recipe: {recipe.Name}");
                        continue;
                    }

                    _recipes.Add(recipe);
                    imported++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to import recipe: {ex.Message}");
                }
            }

            if (imported > 0)
            {
                _fileService.SaveRecipes(_recipes);
            }

            return imported;
        }

        public void ExportRecipes(string destinationPath)
        {
            try
            {
                var directory = Path.GetDirectoryName(destinationPath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // Blank lines between recipes for readability, but each recipe remains on a single line for re-import compatibility
                using (var writer = new StreamWriter(destinationPath, false))
                {
                    for (int i = 0; i < _recipes.Count; i++)
                    {
                        writer.WriteLine(_recipes[i].Serialize());
                        if (i < _recipes.Count - 1)
                        {
                            writer.WriteLine(); // blank line between recipes
                        }
                    }
                }
                Console.WriteLine($"Recipes exported to {destinationPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error exporting recipes: {ex.Message}");
            }
        }

        public bool RecipeExists(string name)
        {
            return _recipes.Any(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public int GetRecipeCount()
        {
            return _recipes.Count;
        }

        public void DisplayAllRecipes()
        {
            if (!_recipes.Any())
            {
                Console.WriteLine("No recipes available.");
                return;
            }

            Console.WriteLine($"\n=== All Recipes ({_recipes.Count}) ===\n");
            foreach (var recipe in _recipes)
            {
                recipe.DisplayRecipe();
                Console.WriteLine();
            }
        }

        public void DisplayRecipeDetails(string name)
        {
            var recipe = GetRecipeByName(name);
            if (recipe == null)
            {
                Console.WriteLine($"Recipe '{name}' not found.");
                return;
            }

            Console.WriteLine("\n" + new string('=', 60));
            recipe.DisplayCookingInstructions();
            Console.WriteLine($"\nEstimated Cost: ${recipe.CalculateTotalCost():F2}");
            Console.WriteLine($"Nutritional Info: {recipe.GetNutritionalInfo()}");
            Console.WriteLine($"Summary: {recipe.GetSummary()}");
            if (recipe.DietaryTags.Any())
            {
                Console.WriteLine($"Dietary Tags: {string.Join(", ", recipe.DietaryTags)}");
            }
            Console.WriteLine(new string('=', 60));
        }

        private Recipe DeserializeRecipe(string data)
        {
            var parts = data.Split('|');
            if (parts.Length == 0)
                return null;

            Recipe recipe = parts[0] switch
            {
                "DessertRecipe" => new DessertRecipe(),
                "VegetarianRecipe" => new VegetarianRecipe(),
                "QuickRecipe" => new QuickRecipe(),
                "MainCourseRecipe" => new MainCourseRecipe(),
                _ => null
            };

            recipe?.Deserialize(data);
            return recipe;
        }
    }
}

