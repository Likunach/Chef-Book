using ChefBook.Models;

namespace ChefBook.Services
{
    public static class PriceCalculator
    {
        public static double CalculateRecipeCost(Recipe recipe)
        {
            var fileService = new FileService();
            var prices = fileService.LoadIngredientPrices();

            double total = 0;
            foreach (var ingredient in recipe.Ingredients)
            {
                var normalized = NormalizeIngredientName(ingredient);
                total += GetPriceFromDictionary(normalized, prices);
            }

            return total;
        }

        private static double GetPriceFromDictionary(string ingredient, Dictionary<string, double> prices)
        {
            if (prices.ContainsKey(ingredient))
                return prices[ingredient];

            var normalized = NormalizeIngredientName(ingredient);
            if (prices.ContainsKey(normalized))
                return prices[normalized];

            var plural = normalized + "s";
            if (prices.ContainsKey(plural))
                return prices[plural];

            var es = normalized + "es";
            if (prices.ContainsKey(es))
                return prices[es];

            if (normalized.EndsWith("y"))
            {
                var ies = normalized[..^1] + "ies";
                if (prices.ContainsKey(ies))
                    return prices[ies];
            }

            var matchingKey = prices.Keys
                .FirstOrDefault(key => normalized.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                                      key.Contains(normalized, StringComparison.OrdinalIgnoreCase));

            return matchingKey != null ? prices[matchingKey] : 2.0; // default if not found
        }

        private static string NormalizeIngredientName(string ingredient)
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

        private static string ExtractBaseIngredient(string ingredient)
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
    }
}



