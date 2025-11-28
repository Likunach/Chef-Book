using ChefBook.Models;
using System.Globalization;

namespace ChefBook.Services
{
    public class ShoppingCartManager
    {
        private readonly RecipeManager _recipeManager;
        private readonly FileService _fileService;
        private readonly Dictionary<string, double> _ingredientPrices;
        private readonly Dictionary<string, int> _cart;

        public ShoppingCartManager(RecipeManager recipeManager, FileService fileService)
        {
            _recipeManager = recipeManager;
            _fileService = fileService;
            _ingredientPrices = _fileService.LoadIngredientPrices();
            _cart = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        public void AddIngredientsToCart(IEnumerable<string> ingredients)
        {
            foreach (var ingredient in ingredients)
            {
                var normalized = NormalizeIngredientName(ingredient);
                EnsurePriceForIngredient(ingredient, normalized);

                if (_cart.ContainsKey(normalized))
                    _cart[normalized]++;
                else
                    _cart[normalized] = 1;
            }
            SaveCartToFile();
            Console.WriteLine("\nCart saved to Data/shopping_cart.txt");
            DisplayCart();
        }

        public void GenerateShoppingCartForRecipes(List<string> recipeNames)
        {
            var allIngredients = new List<string>();

            foreach (var recipeName in recipeNames)
            {
                var recipe = _recipeManager.GetRecipeByName(recipeName);
                if (recipe != null)
                {
                    allIngredients.AddRange(recipe.Ingredients);
                }
                else
                {
                    Console.WriteLine($"Recipe '{recipeName}' not found.");
                }
            }

            if (!allIngredients.Any())
            {
                Console.WriteLine("No valid recipes were provided.");
                return;
            }

            AddIngredientsToCart(allIngredients);
        }

        public void DisplayCart()
        {
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("CURRENT SHOPPING CART");
            Console.WriteLine(new string('=', 60) + "\n");

            if (!_cart.Any())
            {
                Console.WriteLine("Cart is empty.");
                Console.WriteLine(new string('=', 60));
                return;
            }

            double totalCost = 0;
            foreach (var item in _cart.OrderBy(kvp => kvp.Key))
            {
                var displayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(item.Key.Replace("-", " "));
                var itemCost = GetIngredientPrice(item.Key) * item.Value;
                totalCost += itemCost;
                Console.WriteLine($"  {displayName} (x{item.Value}) - ${itemCost:F2}");
            }

            Console.WriteLine("\n" + new string('-', 60));
            Console.WriteLine($"  TOTAL: ${totalCost:F2}");
            Console.WriteLine(new string('=', 60));
        }

        public void AddIngredientPrice(string ingredient, double price)
        {
            if (price < 0)
            {
                Console.WriteLine("Price cannot be negative.");
                return;
            }

            _ingredientPrices[ingredient] = price;
            _fileService.SaveIngredientPrices(_ingredientPrices);
        }

        private double GetIngredientPrice(string ingredient)
        {
            if (HasKnownPrice(ingredient))
            {
                if (_ingredientPrices.ContainsKey(ingredient))
                    return _ingredientPrices[ingredient];

                var normalizedExisting = NormalizeIngredientName(ingredient);
                if (_ingredientPrices.ContainsKey(normalizedExisting))
                    return _ingredientPrices[normalizedExisting];

                var pluralExisting = normalizedExisting + "s";
                if (_ingredientPrices.ContainsKey(pluralExisting))
                    return _ingredientPrices[pluralExisting];

                var esExisting = normalizedExisting + "es";
                if (_ingredientPrices.ContainsKey(esExisting))
                    return _ingredientPrices[esExisting];

                if (normalizedExisting.EndsWith("y"))
                {
                    var iesExisting = normalizedExisting[..^1] + "ies";
                    if (_ingredientPrices.ContainsKey(iesExisting))
                        return _ingredientPrices[iesExisting];
                }

                var normalizedKeyExisting = NormalizeIngredientName(ingredient);
                var matchingExisting = _ingredientPrices.Keys
                    .FirstOrDefault(key => normalizedKeyExisting.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                                           key.Contains(normalizedKeyExisting, StringComparison.OrdinalIgnoreCase));

                if (matchingExisting != null)
                    return _ingredientPrices[matchingExisting];
            }

            var normalized = NormalizeIngredientName(ingredient);

            if (_ingredientPrices.ContainsKey(ingredient))
                return _ingredientPrices[ingredient];

            if (_ingredientPrices.ContainsKey(normalized))
                return _ingredientPrices[normalized];

            var plural = normalized + "s";
            if (_ingredientPrices.ContainsKey(plural))
                return _ingredientPrices[plural];

            var es = normalized + "es";
            if (_ingredientPrices.ContainsKey(es))
                return _ingredientPrices[es];

            if (normalized.EndsWith("y"))
            {
                var ies = normalized[..^1] + "ies";
                if (_ingredientPrices.ContainsKey(ies))
                    return _ingredientPrices[ies];
            }

            var matchingKey = _ingredientPrices.Keys
                .FirstOrDefault(key => normalized.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                                      key.Contains(normalized, StringComparison.OrdinalIgnoreCase));

            return matchingKey != null ? _ingredientPrices[matchingKey] : 2.0; // Default price
        }

        private bool HasKnownPrice(string ingredient)
        {
            if (_ingredientPrices.ContainsKey(ingredient))
                return true;

            var normalized = NormalizeIngredientName(ingredient);
            if (_ingredientPrices.ContainsKey(normalized))
                return true;

            var plural = normalized + "s";
            if (_ingredientPrices.ContainsKey(plural))
                return true;

            var es = normalized + "es";
            if (_ingredientPrices.ContainsKey(es))
                return true;

            if (normalized.EndsWith("y"))
            {
                var ies = normalized[..^1] + "ies";
                if (_ingredientPrices.ContainsKey(ies))
                    return true;
            }

            var matchingKey = _ingredientPrices.Keys
                .FirstOrDefault(key => normalized.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                                      key.Contains(normalized, StringComparison.OrdinalIgnoreCase));

            return matchingKey != null;
        }

        private string ExtractBaseIngredient(string ingredient)
        {
            var words = ingredient.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var commonUnits = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "cup", "cups", "tbsp", "tsp", "oz", "lb", "g", "kg", "ml", "l",
                "tablespoon", "tablespoons", "teaspoon", "teaspoons",
                "ounce", "ounces", "pound", "pounds", "gram", "grams",
                "kilogram", "kilograms", "liter", "liters", "milliliter", "milliliters",
                "chopped", "diced", "sliced", "minced", "fresh", "dried"
            };

            var relevantWords = words
                .Where(w => !double.TryParse(w, out _) && !commonUnits.Contains(w))
                .ToList();

            return relevantWords.Any() ? string.Join(" ", relevantWords) : ingredient;
        }

        private void SaveCartToFile()
        {
            try
            {
                var filePath = Path.Combine("Data", "shopping_cart.txt");

                using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                using (var writer = new StreamWriter(fs))
                {
                    writer.WriteLine($"Shopping Cart - Updated: {DateTime.Now:yyyy-MM-dd HH:mm}");
                    writer.WriteLine(new string('=', 60));
                    writer.WriteLine();

                    double totalCost = 0;
                    foreach (var item in _cart.OrderBy(kvp => kvp.Key))
                    {
                        var itemCost = GetIngredientPrice(item.Key) * item.Value;
                        totalCost += itemCost;
                        var displayName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(item.Key.Replace("-", " "));
                        writer.WriteLine($"[ ] {displayName} (x{item.Value}) - ${itemCost:F2}");
                    }

                    writer.WriteLine();
                    writer.WriteLine(new string('-', 60));
                    writer.WriteLine($"TOTAL: ${totalCost:F2}");
                    writer.WriteLine(new string('=', 60));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving shopping cart: {ex.Message}");
            }
        }

        public void DisplayIngredientPrices()
        {
            Console.WriteLine("\n=== Ingredient Prices ===\n");

            foreach (var kvp in _ingredientPrices.OrderBy(kvp => kvp.Key))
            {
                Console.WriteLine($"  {kvp.Key,-20} : ${kvp.Value:F2}");
            }
        }

        public double CalculateRecipeCost(Recipe recipe)
        {
            double totalCost = 0;

            foreach (var ingredient in recipe.Ingredients)
            {
                var normalized = NormalizeIngredientName(ingredient);
                totalCost += GetIngredientPrice(normalized);
            }

            return totalCost;
        }

        public double CalculateRecipeCostWithPrompts(Recipe recipe)
        {
            double totalCost = 0;

            foreach (var ingredient in recipe.Ingredients)
            {
                var normalized = NormalizeIngredientName(ingredient);
                EnsurePriceForIngredient(ingredient, normalized);
                totalCost += GetIngredientPrice(normalized);
            }

            return totalCost;
        }

        private void EnsurePriceForIngredient(string ingredient, string normalized)
        {
            if (HasKnownPrice(ingredient))
                return;

            Console.WriteLine($"\nWe don't have a price for '{ingredient}' in the database.");
            Console.Write("Please enter a price for one unit (e.g., 2.50): ");
            var input = Console.ReadLine();

            double price;
            if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out price) ||
                double.TryParse(input, NumberStyles.Any, CultureInfo.CurrentCulture, out price))
            {
                if (price < 0)
                {
                    Console.WriteLine("Price cannot be negative. Using $0.00.");
                    price = 0;
                }

                _ingredientPrices[normalized] = price;
                _fileService.SaveIngredientPrices(_ingredientPrices);
                Console.WriteLine($"Saved price ${price:F2} for '{normalized}'.");
            }
            else
            {
                Console.WriteLine("Invalid price entered. Using default price $2.00 for now.");
                if (!_ingredientPrices.ContainsKey(normalized))
                {
                    _ingredientPrices[normalized] = 2.0;
                    _fileService.SaveIngredientPrices(_ingredientPrices);
                }
            }
        }

        private string NormalizeIngredientName(string ingredient)
        {
            var baseName = ExtractBaseIngredient(ingredient).Trim();
            if (string.IsNullOrWhiteSpace(baseName))
                return ingredient.Trim().ToLowerInvariant();

            var lower = baseName.ToLowerInvariant();

            if (lower.EndsWith("ies") && lower.Length > 3)
                lower = lower[..^3] + "y";
            else if (lower.EndsWith("es") && lower.Length > 2 && !lower.EndsWith("ses"))
                lower = lower[..^2];
            else if (lower.EndsWith("s") && lower.Length > 1)
                lower = lower[..^1];

            return lower;
        }
    }
}

