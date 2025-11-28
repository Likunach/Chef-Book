using ChefBook.Models;

namespace ChefBook.Services
{
    public class FileService
    {
        private readonly string _dataDirectory;
        private readonly string _recipesFile;
        private readonly string _ingredientPricesFile;
        private readonly string _shoppingListFile;

        public FileService(string dataDirectory = "Data")
        {
            _dataDirectory = dataDirectory;
            _recipesFile = Path.Combine(_dataDirectory, "recipes.txt");
            _ingredientPricesFile = Path.Combine(_dataDirectory, "ingredients_prices.txt");
            _shoppingListFile = Path.Combine(_dataDirectory, "shopping_list.txt");

            InitializeDataDirectory();
        }

        private void InitializeDataDirectory()
        {
            try
            {
                if (!Directory.Exists(_dataDirectory))
                {
                    Directory.CreateDirectory(_dataDirectory);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating data directory: {ex.Message}");
            }
        }

        public List<Recipe> LoadRecipes()
        {
            var recipes = new List<Recipe>();

            try
            {
                if (!File.Exists(_recipesFile))
                {
                    return recipes;
                }

                using (var fs = new FileStream(_recipesFile, FileMode.Open, FileAccess.Read))
                using (var reader = new StreamReader(fs))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        try
                        {
                            var recipe = DeserializeRecipe(line);
                            if (recipe != null)
                                recipes.Add(recipe);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error deserializing recipe: {ex.Message}");
                        }
                    }
                }

            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Recipes file not found. Starting with empty recipe list.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"I/O Error reading recipes: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied to recipes file: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error loading recipes: {ex.Message}");
            }

            return recipes;
        }

        public void SaveRecipes(List<Recipe> recipes)
        {
            try
            {
                using (var fs = new FileStream(_recipesFile, FileMode.Create, FileAccess.Write))
                using (var writer = new StreamWriter(fs))
                {
                    foreach (var recipe in recipes)
                    {
                        writer.WriteLine(recipe.Serialize());
                    }
                }

            }
            catch (IOException ex)
            {
                Console.WriteLine($"I/O Error saving recipes: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Access denied to recipes file: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error saving recipes: {ex.Message}");
            }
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
                _ => new QuickRecipe() // Default
            };

            recipe.Deserialize(data);
            return recipe;
        }

        public Dictionary<string, double> LoadIngredientPrices()
        {
            var prices = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            try
            {
                if (File.Exists(_ingredientPricesFile))
                {
                    var lines = File.ReadAllLines(_ingredientPricesFile);
                    foreach (var line in lines)
                    {
                        var parts = line.Split('|');
                        if (parts.Length == 2 && double.TryParse(parts[1], out double price))
                        {
                            prices[parts[0].Trim()] = price;
                        }
                    }
                }
                else
                {
                    prices = GetDefaultIngredientPrices();
                    SaveIngredientPrices(prices);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading ingredient prices: {ex.Message}");
            }

            return prices;
        }

        public void SaveIngredientPrices(Dictionary<string, double> prices)
        {
            try
            {
                using (var fs = new FileStream(_ingredientPricesFile, FileMode.Create, FileAccess.Write))
                using (var writer = new StreamWriter(fs))
                {
                    foreach (var kvp in prices)
                    {
                        writer.WriteLine($"{kvp.Key}|{kvp.Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving ingredient prices: {ex.Message}");
            }
        }

        private Dictionary<string, double> GetDefaultIngredientPrices()
        {
            return new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
            {
                { "eggs", 0.50 },
                { "milk", 1.20 },
                { "flour", 0.80 },
                { "sugar", 1.00 },
                { "butter", 2.50 },
                { "chicken", 5.00 },
                { "beef", 8.00 },
                { "fish", 6.00 },
                { "tomatoes", 1.50 },
                { "onions", 0.80 },
                { "garlic", 0.50 },
                { "salt", 0.30 },
                { "pepper", 1.00 },
                { "oil", 3.00 },
                { "cheese", 4.00 }
            };
        }

        public void SaveShoppingList(List<string> items)
        {
            try
            {
                using (var fs = new FileStream(_shoppingListFile, FileMode.Create, FileAccess.Write))
                using (var writer = new StreamWriter(fs))
                {
                    writer.WriteLine($"Shopping List - Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
                    writer.WriteLine(new string('-', 50));
                    foreach (var item in items)
                    {
                        writer.WriteLine($"[ ] {item}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving shopping list: {ex.Message}");
            }
        }
    }
}

