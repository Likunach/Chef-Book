using ChefBook.Models;
using ChefBook.Services;
using ChefBook.UI;

namespace ChefBook
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Initialize services with dependency injection pattern
                var fileService = new FileService();
                var recipeManager = new RecipeManager(fileService);
                var ingredientMatcher = new IngredientMatcher(recipeManager, fileService);
                var shoppingCartManager = new ShoppingCartManager(recipeManager, fileService);

                // Add sample recipes if none exist
                if (recipeManager.GetRecipeCount() == 0)
                {
                    SeedSampleRecipes(recipeManager);
                    Console.WriteLine("Sample recipes have been added to get you started!");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }

                // Start the console UI
                var consoleUI = new ConsoleUI(recipeManager, fileService, ingredientMatcher,
                                              shoppingCartManager);
                consoleUI.Run();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n!!! CRITICAL ERROR !!!");
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                Console.WriteLine($"\nStack trace: {ex.StackTrace}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }

        // Seeds the application with sample recipes for demonstration
        static void SeedSampleRecipes(RecipeManager recipeManager)
        {
            // Sample Dessert Recipe
            var chocolateCake = new DessertRecipe
            {
                Name = "Chocolate Cake",
                CookingTime = 45,
                Difficulty = "Medium",
                Servings = 8,
                Calories = 450,
                SweetnessLevel = "High",
                RequiresBaking = true,
                Ingredients = new List<string>
                {
                    "2 cups flour",
                    "1.5 cups sugar",
                    "3/4 cup cocoa powder",
                    "2 eggs",
                    "1 cup milk",
                    "1/2 cup butter",
                    "1 tsp vanilla extract"
                },
                Steps = new List<string>
                {
                    "Preheat oven to 180°C (350°F)",
                    "Mix dry ingredients (flour, sugar, cocoa) in a bowl",
                    "Beat eggs, add milk, butter, and vanilla",
                    "Combine wet and dry ingredients",
                    "Pour into greased cake pan",
                    "Bake for 30-35 minutes",
                    "Let cool before serving"
                },
                DietaryTags = new List<string> { "Vegetarian" }
            };

            // Sample Vegetarian Recipe
            var veggiePasta = new VegetarianRecipe
            {
                Name = "Mediterranean Veggie Pasta",
                CookingTime = 25,
                Difficulty = "Easy",
                Servings = 4,
                Calories = 380,
                IsVegan = false,
                ProteinSource = "Cheese",
                Ingredients = new List<string>
                {
                    "400g pasta",
                    "2 tomatoes",
                    "1 bell pepper",
                    "1 onion",
                    "2 cloves garlic",
                    "100g feta cheese",
                    "olive oil",
                    "salt",
                    "pepper"
                },
                Steps = new List<string>
                {
                    "Boil pasta according to package instructions",
                    "Dice vegetables (tomatoes, pepper, onion)",
                    "Sauté garlic in olive oil",
                    "Add vegetables and cook for 5 minutes",
                    "Drain pasta and mix with vegetables",
                    "Top with crumbled feta cheese",
                    "Season with salt and pepper"
                },
                DietaryTags = new List<string> { "Vegetarian", "Mediterranean" }
            };

            // Sample Quick Recipe
            var omelet = new QuickRecipe
            {
                Name = "Quick Cheese Omelet",
                CookingTime = 10,
                Difficulty = "Easy",
                Servings = 1,
                Calories = 320,
                PrepTime = 5,
                OnePotMeal = true,
                Ingredients = new List<string>
                {
                    "3 eggs",
                    "50g cheese",
                    "1 tbsp butter",
                    "salt",
                    "pepper"
                },
                Steps = new List<string>
                {
                    "Beat eggs in a bowl",
                    "Heat butter in a pan",
                    "Pour eggs into pan",
                    "Add cheese when eggs start to set",
                    "Fold omelet in half",
                    "Serve hot"
                },
                DietaryTags = new List<string> { "Vegetarian", "Keto-Friendly" }
            };

            // Sample Main Course Recipe
            var grilledChicken = new MainCourseRecipe
            {
                Name = "Grilled Chicken with Herbs",
                CookingTime = 30,
                Difficulty = "Medium",
                Servings = 4,
                Calories = 280,
                ProteinType = "Chicken",
                RequiresMarination = true,
                MarinationTime = 30,
                Ingredients = new List<string>
                {
                    "4 chicken breasts",
                    "2 tbsp olive oil",
                    "2 cloves garlic",
                    "1 tsp thyme",
                    "1 tsp rosemary",
                    "salt",
                    "pepper",
                    "lemon juice"
                },
                Steps = new List<string>
                {
                    "Mix olive oil, garlic, herbs, and lemon juice",
                    "Marinate chicken for 30 minutes",
                    "Preheat grill to medium-high",
                    "Grill chicken for 6-7 minutes per side",
                    "Check internal temperature reaches 165°F",
                    "Let rest for 5 minutes",
                    "Serve with vegetables"
                },
                DietaryTags = new List<string> { "Gluten-Free", "High-Protein" }
            };

            // Sample Quick Recipe 2
            var avocadoToast = new QuickRecipe
            {
                Name = "Avocado Toast",
                CookingTime = 5,
                Difficulty = "Easy",
                Servings = 1,
                Calories = 250,
                PrepTime = 3,
                OnePotMeal = false,
                Ingredients = new List<string>
                {
                    "2 slices bread",
                    "1 avocado",
                    "1 tomato",
                    "salt",
                    "pepper",
                    "olive oil"
                },
                Steps = new List<string>
                {
                    "Toast the bread",
                    "Mash avocado with fork",
                    "Spread avocado on toast",
                    "Top with sliced tomato",
                    "Drizzle with olive oil",
                    "Season with salt and pepper"
                },
                DietaryTags = new List<string> { "Vegan", "Healthy" }
            };

            // Sample Vegetarian Recipe 2
            var lentilSoup = new VegetarianRecipe
            {
                Name = "Hearty Lentil Soup",
                CookingTime = 40,
                Difficulty = "Easy",
                Servings = 6,
                Calories = 220,
                IsVegan = true,
                ProteinSource = "Lentils",
                Ingredients = new List<string>
                {
                    "1 cup lentils",
                    "2 carrots",
                    "2 celery stalks",
                    "1 onion",
                    "2 cloves garlic",
                    "4 cups vegetable broth",
                    "1 tsp cumin",
                    "salt",
                    "pepper"
                },
                Steps = new List<string>
                {
                    "Dice vegetables",
                    "Sauté onion and garlic in pot",
                    "Add carrots and celery, cook 5 minutes",
                    "Add lentils and broth",
                    "Add cumin, salt, and pepper",
                    "Simmer for 30 minutes",
                    "Serve hot with bread"
                },
                DietaryTags = new List<string> { "Vegan", "Gluten-Free", "High-Fiber" }
            };

            // Sample Dessert Recipe 2
            var fruitSalad = new DessertRecipe
            {
                Name = "Fresh Fruit Salad",
                CookingTime = 10,
                Difficulty = "Easy",
                Servings = 4,
                Calories = 120,
                SweetnessLevel = "Low",
                RequiresBaking = false,
                Ingredients = new List<string>
                {
                    "1 apple",
                    "1 banana",
                    "1 orange",
                    "1 cup strawberries",
                    "1 tbsp honey",
                    "mint leaves"
                },
                Steps = new List<string>
                {
                    "Wash all fruits",
                    "Cut fruits into bite-sized pieces",
                    "Mix in a large bowl",
                    "Drizzle with honey",
                    "Garnish with mint leaves",
                    "Chill for 10 minutes",
                    "Serve fresh"
                },
                DietaryTags = new List<string> { "Vegan", "Gluten-Free", "Healthy" }
            };

            // Sample Main Course Recipe 2
            var beefStirFry = new MainCourseRecipe
            {
                Name = "Beef and Vegetable Stir-Fry",
                CookingTime = 20,
                Difficulty = "Easy",
                Servings = 4,
                Calories = 350,
                ProteinType = "Beef",
                RequiresMarination = true,
                MarinationTime = 15,
                Ingredients = new List<string>
                {
                    "500g beef strips",
                    "2 bell peppers",
                    "1 onion",
                    "2 cloves garlic",
                    "3 tbsp soy sauce",
                    "1 tbsp sesame oil",
                    "1 tsp ginger",
                    "2 cups rice"
                },
                Steps = new List<string>
                {
                    "Marinate beef with soy sauce and ginger",
                    "Cook rice according to instructions",
                    "Heat sesame oil in wok",
                    "Stir-fry beef for 3-4 minutes",
                    "Add vegetables and garlic",
                    "Cook for 5 minutes until tender",
                    "Serve over rice"
                },
                DietaryTags = new List<string> { "High-Protein" }
            };

            // Add all recipes
            recipeManager.AddRecipe(chocolateCake);
            recipeManager.AddRecipe(veggiePasta);
            recipeManager.AddRecipe(omelet);
            recipeManager.AddRecipe(grilledChicken);
            recipeManager.AddRecipe(avocadoToast);
            recipeManager.AddRecipe(lentilSoup);
            recipeManager.AddRecipe(fruitSalad);
            recipeManager.AddRecipe(beefStirFry);

            Console.WriteLine("\n✓ Sample recipes added successfully!");
        }
    }
}

