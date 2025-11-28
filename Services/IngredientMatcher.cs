using ChefBook.Models;

namespace ChefBook.Services
{
    public class IngredientMatcher
    {
        private readonly RecipeManager _recipeManager;
        private readonly FileService _fileService;

        public IngredientMatcher(RecipeManager recipeManager, FileService fileService)
        {
            _recipeManager = recipeManager;
            _fileService = fileService;
        }

        public (List<Recipe> fullyCookable, List<Recipe> almostCookable) FindCookableRecipes(List<string> userIngredients)
        {
            var allRecipes = _recipeManager.GetAllRecipes();
            var normalizedUserIngredients = userIngredients
                .Select(i => i.Trim().ToLower())
                .ToList();

            var fullyCookable = allRecipes
                .Where(r => r.Ingredients.All(ingredient =>
                    normalizedUserIngredients.Any(ui =>
                        ingredient.ToLower().Contains(ui) || ui.Contains(ingredient.ToLower()))))
                .ToList();

            var almostCookable = allRecipes
                .Where(r =>
                {
                    var hasOverlap = r.Ingredients.Any(ingredient =>
                        normalizedUserIngredients.Any(ui =>
                            ingredient.ToLower().Contains(ui) || ui.Contains(ingredient.ToLower())));
                    if (!hasOverlap)
                        return false;

                    var anyMissing = r.Ingredients.Any(ingredient =>
                        !normalizedUserIngredients.Any(ui =>
                            ingredient.ToLower().Contains(ui) || ui.Contains(ingredient.ToLower())));
                    return anyMissing;
                })
                .Where(r => !fullyCookable.Contains(r))
                .ToList();

            return (fullyCookable, almostCookable);
        }

        public List<string> GetMissingIngredients(Recipe recipe, List<string> userIngredients)
        {
            var normalizedUserIngredients = userIngredients
                .Select(i => i.Trim().ToLower())
                .ToList();

            return recipe.Ingredients
                .Where(ingredient =>
                    !normalizedUserIngredients.Any(ui =>
                        ingredient.ToLower().Contains(ui) || ui.Contains(ingredient.ToLower())))
                .ToList();
        }

        public List<string> GenerateShoppingList(List<Recipe> recipes, List<string> userIngredients)
        {
            var shoppingList = new HashSet<string>();

            foreach (var recipe in recipes)
            {
                var missing = GetMissingIngredients(recipe, userIngredients);
                foreach (var ingredient in missing)
                {
                    shoppingList.Add(ingredient);
                }
            }

            var sortedList = shoppingList.OrderBy(i => i).ToList();
            _fileService.SaveShoppingList(sortedList);

            Console.WriteLine($"\nShopping list generated with {sortedList.Count} items!");
            Console.WriteLine("Items needed:");
            foreach (var item in sortedList)
            {
                Console.WriteLine($"  - {item}");
            }

            return sortedList;
        }

        public List<Recipe> SuggestByTime(List<string> userIngredients, int maxMinutes)
        {
            var (fullyCookable, _) = FindCookableRecipes(userIngredients);

            return fullyCookable
                .Where(r => r.CookingTime <= maxMinutes)
                .OrderBy(r => r.CookingTime)
                .ToList();
        }

        public void DisplayCookableRecipes(List<string> userIngredients)
        {
            var (fullyCookable, almostCookable) = FindCookableRecipes(userIngredients);

            if (!fullyCookable.Any() && !almostCookable.Any())
            {
                Console.WriteLine("\n============================================================");
                Console.WriteLine("INGREDIENT MATCHING RESULTS");
                Console.WriteLine("============================================================");
                Console.WriteLine("\nIt looks like none of your ingredients are used in any recipes.");
                Console.WriteLine("You don't have any recipes that include those ingredients yet.");
                Console.WriteLine("You can add a new recipe in 'Manage Recipes' or try a different ingredient list.");
                Console.WriteLine("\n============================================================");
                return;
            }

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("INGREDIENT MATCHING RESULTS");
            Console.WriteLine(new string('=', 60));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ FULLY COOKABLE RECIPES ({fullyCookable.Count})");
            Console.ResetColor();

            if (fullyCookable.Any())
            {
                foreach (var recipe in fullyCookable)
                {
                    Console.WriteLine($"  • {recipe.Name} ({recipe.Category}) - {recipe.CookingTime} min");
                }
            }
            else
            {
                Console.WriteLine("  No recipes can be fully made with current ingredients.");
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n⚠ ALMOST COOKABLE RECIPES ({almostCookable.Count})");
            Console.ResetColor();

            if (almostCookable.Any())
            {
                foreach (var recipe in almostCookable)
                {
                    var missing = GetMissingIngredients(recipe, userIngredients);
                    Console.WriteLine($"  • {recipe.Name} ({recipe.Category}) - Missing {missing.Count} ingredient(s):");
                    Console.WriteLine($"    → {string.Join(", ", missing)}");
                }
            }
            else
            {
                Console.WriteLine("  No recipes are close to being cookable.");
            }

            Console.WriteLine("\n" + new string('=', 60));
        }

        public Dictionary<string, int> GetIngredientUsageStats()
        {
            var allRecipes = _recipeManager.GetAllRecipes();
            var ingredientCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var recipe in allRecipes)
            {
                foreach (var ingredient in recipe.Ingredients)
                {
                    var baseIngredient = ingredient.Split(' ').Last();
                    
                    if (ingredientCounts.ContainsKey(baseIngredient))
                        ingredientCounts[baseIngredient]++;
                    else
                        ingredientCounts[baseIngredient] = 1;
                }
            }

            return ingredientCounts
                .OrderByDescending(kvp => kvp.Value)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        public List<string> SuggestVersatileIngredients(int count = 10)
        {
            var stats = GetIngredientUsageStats();
            return stats.Keys.Take(count).ToList();
        }
    }
}

