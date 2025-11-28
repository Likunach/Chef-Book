using ChefBook.Models;
using ChefBook.Services;

namespace ChefBook.UI
{
    public class ConsoleUI
    {
        private readonly RecipeManager _recipeManager;
        private readonly FileService _fileService;
        private readonly IngredientMatcher _ingredientMatcher;
        private readonly ShoppingCartManager _shoppingCartManager;

        public ConsoleUI(RecipeManager recipeManager, FileService fileService,
                        IngredientMatcher ingredientMatcher,
                        ShoppingCartManager shoppingCartManager)
        {
            _recipeManager = recipeManager;
            _fileService = fileService;
            _ingredientMatcher = ingredientMatcher;
            _shoppingCartManager = shoppingCartManager;
        }

        public void Run()
        {
            Console.Clear();
            DisplayWelcomeMessage();

            bool running = true;
            while (running)
            {
                DisplayMainMenu();
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ManageRecipesMenu();
                        break;
                    case "2":
                        WhatCanICook();
                        break;
                    case "3":
                        CookMode();
                        break;
                    case "4":
                        ShoppingCartMenu();
                        break;
                    case "5":
                        ImportExportMenu();
                        break;
                    case "0":
                        running = false;
                        DisplayExitMessage();
                        break;
                    default:
                        Console.WriteLine("\nInvalid choice. Please try again.");
                        Pause();
                        break;
                }
            }
        }

        private void DisplayWelcomeMessage()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
╔═══════════════════════════════════════════════════════════╗
║                                                           ║
║           🍳  WELCOME TO Chef Book  🍳                    ║
║                                                           ║
║         Your Ultimate Cooking Companion                   ║
║                                                           ║
╚═══════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void DisplayMainMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              Chef Book MAIN MENU                          ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine("\n  1.  📚 Manage Recipes");
            Console.WriteLine("  2.  🔍 What Can I Cook?");
            Console.WriteLine("  3.  👨‍🍳 Cook Mode");
            Console.WriteLine("  4.  🛍️  Shopping Cart");
            Console.WriteLine("  5.  📤 Import/Export Recipes");
            Console.WriteLine("  0.  🚪 Exit");

            Console.Write("\n  Enter your choice: ");
        }

        // === 1. MANAGE RECIPES MENU ===
        private void ManageRecipesMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n╔═══════════════════════════════════════════╗");
                Console.WriteLine("║          MANAGE RECIPES                   ║");
                Console.WriteLine("╚═══════════════════════════════════════════╝");
                Console.WriteLine("\n  1. Add New Recipe");
                Console.WriteLine("  2. View All Recipes");
                Console.WriteLine("  3. View Recipe Details");
                Console.WriteLine("  4. Edit Recipe");
                Console.WriteLine("  5. Delete Recipe");
                Console.WriteLine("  6. Search Recipes");
                Console.WriteLine("  7. Filter & Sort");
                Console.WriteLine("  0. Back to Main Menu");

                Console.Write("\n  Enter your choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewRecipe();
                        break;
                    case "2":
                        _recipeManager.DisplayAllRecipes();
                        Pause();
                        break;
                    case "3":
                        ViewRecipeDetails();
                        break;
                    case "4":
                        EditRecipe();
                        break;
                    case "5":
                        DeleteRecipe();
                        break;
                    case "6":
                        SearchRecipes();
                        break;
                    case "7":
                        FilterAndSortMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice.");
                        Pause();
                        break;
                }
            }
        }

        private void AddNewRecipe()
        {
            Console.Clear();
            Console.WriteLine("\n=== ADD NEW RECIPE ===\n");

            try
            {
                Console.WriteLine("Select recipe type:");
                Console.WriteLine("  1. Dessert");
                Console.WriteLine("  2. Vegetarian");
                Console.WriteLine("  3. Quick (under 30 min)");
                Console.WriteLine("  4. Main Course");
                Console.Write("\nChoice: ");
                var typeChoice = Console.ReadLine();

                Recipe recipe = typeChoice switch
                {
                    "1" => new DessertRecipe(),
                    "2" => new VegetarianRecipe(),
                    "3" => new QuickRecipe(),
                    "4" => new MainCourseRecipe(),
                    _ => new QuickRecipe()
                };

                Console.Write("\nRecipe Name: ");
                recipe.Name = Console.ReadLine();

                Console.Write("Category (e.g., Dessert, Main Course, Quick): ");
                var category = Console.ReadLine();
                recipe.Category = string.IsNullOrWhiteSpace(category) ? "Other" : category.Trim();

                Console.Write("Cooking Time (minutes): ");
                recipe.CookingTime = int.Parse(Console.ReadLine() ?? "30");

                Console.Write("Difficulty (Easy/Medium/Hard): ");
                recipe.Difficulty = Console.ReadLine() ?? "Medium";

                Console.Write("Servings: ");
                recipe.Servings = int.Parse(Console.ReadLine() ?? "2");

                Console.Write("Calories: ");
                recipe.Calories = double.Parse(Console.ReadLine() ?? "0");

                // Ingredients
                Console.WriteLine("\nEnter ingredients (one per line, empty line to finish):");
                while (true)
                {
                    Console.Write("  Ingredient: ");
                    var ingredient = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(ingredient))
                        break;
                    recipe.Ingredients.Add(ingredient);
                }

                // Steps
                Console.WriteLine("\nEnter cooking steps (one per line, empty line to finish):");
                int stepNum = 1;
                while (true)
                {
                    Console.Write($"  Step {stepNum}: ");
                    var step = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(step))
                        break;
                    recipe.Steps.Add(step);
                    stepNum++;
                }

                // Dietary tags
                Console.WriteLine("\nEnter dietary tags (comma-separated, e.g., Vegan,Gluten-Free): ");
                var tags = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(tags))
                {
                    recipe.DietaryTags.AddRange(tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => t.Trim()));
                }

                // Type-specific properties
                if (recipe is DessertRecipe dessert)
                {
                    Console.Write("Sweetness Level (Low/Medium/High): ");
                    dessert.SweetnessLevel = Console.ReadLine() ?? "Medium";
                    Console.Write("Requires Baking (yes/no): ");
                    dessert.RequiresBaking = Console.ReadLine()?.ToLower() == "yes";
                }
                else if (recipe is VegetarianRecipe veg)
                {
                    Console.Write("Is Vegan (yes/no): ");
                    veg.IsVegan = Console.ReadLine()?.ToLower() == "yes";
                    Console.Write("Protein Source: ");
                    veg.ProteinSource = Console.ReadLine();
                }
                else if (recipe is QuickRecipe quick)
                {
                    Console.Write("Prep Time (minutes): ");
                    quick.PrepTime = int.Parse(Console.ReadLine() ?? "10");
                    Console.Write("One-Pot Meal (yes/no): ");
                    quick.OnePotMeal = Console.ReadLine()?.ToLower() == "yes";
                }
                else if (recipe is MainCourseRecipe main)
                {
                    Console.Write("Protein Type (Chicken/Beef/Fish/Pork/etc.): ");
                    main.ProteinType = Console.ReadLine();
                    Console.Write("Requires Marination (yes/no): ");
                    main.RequiresMarination = Console.ReadLine()?.ToLower() == "yes";
                    if (main.RequiresMarination)
                    {
                        Console.Write("Marination Time (minutes): ");
                        main.MarinationTime = int.Parse(Console.ReadLine() ?? "30");
                    }
                }

                _recipeManager.AddRecipe(recipe);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Recipe '{recipe.Name}' added successfully!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n✗ Error adding recipe: {ex.Message}");
                Console.ResetColor();
            }

            Pause();
        }

        private void ViewRecipeDetails()
        {
            Console.Write("\nEnter recipe name: ");
            var name = Console.ReadLine();
            var recipe = _recipeManager.GetRecipeByName(name);
            if (recipe == null)
            {
                Console.WriteLine("Recipe not found.");
                Pause();
                return;
            }

            Console.WriteLine("\n" + new string('=', 60));
            recipe.DisplayCookingInstructions();

            // Use shopping cart prices and prompt for any missing ones to get the real cost
            var realCost = _shoppingCartManager.CalculateRecipeCostWithPrompts(recipe);
            Console.WriteLine($"\nTotal Ingredient Cost: ${realCost:F2}");
            Console.WriteLine($"Nutritional Info: {recipe.GetNutritionalInfo()}");
            Console.WriteLine($"Summary: {recipe.GetSummary()}");
            if (recipe.DietaryTags.Any())
            {
                Console.WriteLine($"Dietary Tags: {string.Join(", ", recipe.DietaryTags)}");
            }
            Console.WriteLine(new string('=', 60));

            Pause();
        }

        private void EditRecipe()
        {
            Console.Write("\nEnter recipe name to edit: ");
            var name = Console.ReadLine();

            var recipe = _recipeManager.GetRecipeByName(name);
            if (recipe == null)
            {
                Console.WriteLine("Recipe not found.");
                Pause();
                return;
            }

            var originalName = name;

            while (true)
            {
                Console.WriteLine("\nEdit recipe (press Enter to keep current value):");

                Console.Write($"Name [{recipe.Name}]: ");
                var newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                    recipe.Name = newName;

                Console.Write($"Category [{recipe.Category}]: ");
                var newCategory = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newCategory))
                    recipe.Category = newCategory;

                Console.Write($"Cooking Time (minutes) [{recipe.CookingTime}]: ");
                var timeStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(timeStr) && int.TryParse(timeStr, out int time))
                    recipe.CookingTime = time;

                Console.Write($"Difficulty [{recipe.Difficulty}]: ");
                var diffStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(diffStr))
                    recipe.Difficulty = diffStr;

                Console.Write($"Servings [{recipe.Servings}]: ");
                var servingsStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(servingsStr) && int.TryParse(servingsStr, out int servings))
                    recipe.Servings = servings;

                Console.Write($"Calories [{recipe.Calories}]: ");
                var calStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(calStr) && double.TryParse(calStr, out double calories))
                    recipe.Calories = calories;

                Console.Write("\nEdit ingredients? (yes/no): ");
                var editIngredients = Console.ReadLine();
                if (string.Equals(editIngredients, "yes", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nCurrent ingredients:");
                    for (int i = 0; i < recipe.Ingredients.Count; i++)
                    {
                        Console.WriteLine($"  {i + 1}. {recipe.Ingredients[i]}");
                    }

                    Console.WriteLine("\nEnter new ingredients (one per line, empty line to finish).");
                    Console.WriteLine("Leave completely empty to keep the current list.");
                    var newIngredients = new List<string>();
                    while (true)
                    {
                        Console.Write("  Ingredient: ");
                        var ing = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(ing))
                            break;
                        newIngredients.Add(ing);
                    }

                    if (newIngredients.Any())
                    {
                        recipe.Ingredients = newIngredients;
                    }
                }

                Console.Write("\nEdit steps? (yes/no): ");
                var editSteps = Console.ReadLine();
                if (string.Equals(editSteps, "yes", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nCurrent steps:");
                    for (int i = 0; i < recipe.Steps.Count; i++)
                    {
                        Console.WriteLine($"  Step {i + 1}: {recipe.Steps[i]}");
                    }

                    Console.WriteLine("\nEnter new steps (one per line, empty line to finish).");
                    Console.WriteLine("Leave completely empty to keep the current list.");
                    var newSteps = new List<string>();
                    int stepNum = 1;
                    while (true)
                    {
                        Console.Write($"  Step {stepNum}: ");
                        var step = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(step))
                            break;
                        newSteps.Add(step);
                        stepNum++;
                    }

                    if (newSteps.Any())
                    {
                        recipe.Steps = newSteps;
                    }
                }

                Console.Write("\nEdit dietary tags? (yes/no): ");
                var editTags = Console.ReadLine();
                if (string.Equals(editTags, "yes", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"\nCurrent tags: {string.Join(", ", recipe.DietaryTags)}");
                    Console.Write("New tags (comma-separated, leave empty to keep current): ");
                    var tagsStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(tagsStr))
                    {
                        recipe.DietaryTags = tagsStr
                            .Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(t => t.Trim())
                            .ToList();
                    }
                }

                // Type-specific fields
                if (recipe is DessertRecipe dessert)
                {
                    Console.Write($"\nSweetness Level [{dessert.SweetnessLevel}]: ");
                    var s = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(s))
                        dessert.SweetnessLevel = s;

                    Console.Write($"Requires Baking (yes/no) [{(dessert.RequiresBaking ? "yes" : "no")}]: ");
                    var rb = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(rb))
                        dessert.RequiresBaking = rb.Trim().ToLower() == "yes";
                }
                else if (recipe is VegetarianRecipe veg)
                {
                    Console.Write($"\nIs Vegan (yes/no) [{(veg.IsVegan ? "yes" : "no")}]: ");
                    var v = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(v))
                        veg.IsVegan = v.Trim().ToLower() == "yes";

                    Console.Write($"Protein Source [{veg.ProteinSource}]: ");
                    var ps = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(ps))
                        veg.ProteinSource = ps;
                }
                else if (recipe is QuickRecipe quick)
                {
                    Console.Write($"\nPrep Time (minutes) [{quick.PrepTime}]: ");
                    var prepStr = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(prepStr) && int.TryParse(prepStr, out int prep))
                        quick.PrepTime = prep;

                    Console.Write($"One-Pot Meal (yes/no) [{(quick.OnePotMeal ? "yes" : "no")}]: ");
                    var op = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(op))
                        quick.OnePotMeal = op.Trim().ToLower() == "yes";
                }
                else if (recipe is MainCourseRecipe main)
                {
                    Console.Write($"\nProtein Type [{main.ProteinType}]: ");
                    var pt = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(pt))
                        main.ProteinType = pt;

                    Console.Write($"Requires Marination (yes/no) [{(main.RequiresMarination ? "yes" : "no")}]: ");
                    var rm = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(rm))
                        main.RequiresMarination = rm.Trim().ToLower() == "yes";

                    if (main.RequiresMarination)
                    {
                        Console.Write($"Marination Time (minutes) [{main.MarinationTime}]: ");
                        var mtStr = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(mtStr) && int.TryParse(mtStr, out int mt))
                            main.MarinationTime = mt;
                    }
                }

                Console.Write("\nDo you want to make more changes to this recipe? (yes/no): ");
                var again = Console.ReadLine();
                if (!string.Equals(again, "yes", StringComparison.OrdinalIgnoreCase))
                    break;
            }

            _recipeManager.UpdateRecipe(originalName, recipe);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✓ Recipe updated successfully!");
            Console.ResetColor();
            Pause();
        }

        private void DeleteRecipe()
        {
            Console.Write("\nEnter recipe name to delete: ");
            var name = Console.ReadLine();

            Console.Write($"Are you sure you want to delete '{name}'? (yes/no): ");
            var confirm = Console.ReadLine();

            if (confirm?.ToLower() == "yes")
            {
                _recipeManager.DeleteRecipe(name);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Recipe deleted successfully!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\nDeletion cancelled.");
            }

            Pause();
        }

        private void SearchRecipes()
        {
            Console.WriteLine("\n1. Search by keyword");
            Console.WriteLine("2. Search by ingredient");
            Console.Write("\nChoice: ");
            var choice = Console.ReadLine();

            Console.Write("Enter search term: ");
            var searchTerm = Console.ReadLine();

            List<Recipe> results = choice == "1"
                ? _recipeManager.SearchByKeyword(searchTerm)
                : _recipeManager.SearchByIngredient(searchTerm);

            Console.WriteLine($"\nFound {results.Count} recipe(s):");
            foreach (var recipe in results)
            {
                Console.WriteLine($"  • {recipe.Name} ({recipe.Category}) - {recipe.CookingTime} min");
            }

            Pause();
        }

        private void FilterAndSortMenu()
        {
            Console.Clear();
            Console.WriteLine("\n=== FILTER & SORT ===");
            Console.WriteLine("1. Sort by cooking time");
            Console.WriteLine("2. Sort by difficulty");
            Console.WriteLine("3. Sort by calories");
            Console.WriteLine("4. Filter by category");
            Console.WriteLine("5. Filter by difficulty");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine();
            List<Recipe> results = new List<Recipe>();

            switch (choice)
            {
                case "1":
                    results = _recipeManager.SortByTime();
                    break;
                case "2":
                    results = _recipeManager.SortByDifficulty();
                    break;
                case "3":
                    results = _recipeManager.SortByCalories();
                    break;
                case "4":
                    var categories = _recipeManager.GetCategoryDistribution().Keys.OrderBy(c => c).ToList();
                    if (categories.Any())
                    {
                        Console.WriteLine("\nAvailable categories:");
                        foreach (var c in categories)
                        {
                            Console.WriteLine($"  • {c}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nNo categories found. Add some recipes first.");
                        Pause();
                        return;
                    }

                    Console.Write("\nEnter category: ");
                    results = _recipeManager.GetRecipesByCategory(Console.ReadLine());
                    break;
                case "5":
                    Console.Write("Enter difficulty (Easy/Medium/Hard): ");
                    results = _recipeManager.GetRecipesByDifficulty(Console.ReadLine());
                    break;
            }

            Console.WriteLine();

            if (!results.Any())
            {
                Console.WriteLine("\nNo recipes found for this option.");
                Pause();
                return;
            }

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"\nResults by cooking time ({results.Count}):");
                    foreach (var recipe in results)
                    {
                        Console.WriteLine(
                            $"  • {recipe.Name} - {recipe.CookingTime} min, {recipe.Difficulty}, {recipe.Calories} cal");
                    }
                    break;
                case "2":
                    Console.WriteLine($"\nResults by difficulty ({results.Count}):");
                    foreach (var recipe in results)
                    {
                        Console.WriteLine(
                            $"  • {recipe.Name} - {recipe.Difficulty}, {recipe.CookingTime} min, {recipe.Calories} cal");
                    }
                    break;
                case "3":
                    Console.WriteLine($"\nResults by calories ({results.Count}):");
                    foreach (var recipe in results)
                    {
                        Console.WriteLine(
                            $"  • {recipe.Name} - {recipe.Calories} cal, {recipe.CookingTime} min, {recipe.Difficulty}");
                    }
                    break;
                case "4":
                    Console.WriteLine($"\nResults for selected category ({results.Count}):");
                    foreach (var recipe in results)
                    {
                        Console.WriteLine(
                            $"  • {recipe.Name} ({recipe.Category}) - {recipe.CookingTime} min, {recipe.Calories} cal");
                    }
                    break;
                case "5":
                    Console.WriteLine($"\nResults for selected difficulty ({results.Count}):");
                    foreach (var recipe in results)
                    {
                        Console.WriteLine(
                            $"  • {recipe.Name} - {recipe.Difficulty}, {recipe.CookingTime} min, {recipe.Calories} cal");
                    }
                    break;
            }

            Pause();
        }

        // === 2. WHAT CAN I COOK? ===
        private void WhatCanICook()
        {
            Console.Clear();
            Console.WriteLine("\n=== WHAT CAN I COOK? ===\n");
            Console.WriteLine("Enter your available ingredients (comma-separated):");
            Console.Write("> ");

            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No ingredients entered.");
                Pause();
                return;
            }

            var userIngredients = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(i => i.Trim())
                .ToList();

            _ingredientMatcher.DisplayCookableRecipes(userIngredients);

            var (fullyCookable, almostCookable) = _ingredientMatcher.FindCookableRecipes(userIngredients);

            if (!fullyCookable.Any() && !almostCookable.Any())
            {
                // Message already shown inside DisplayCookableRecipes
                Pause();
                return;
            }

            if (almostCookable.Any())
            {
                Console.WriteLine("\nOptions:");
                Console.WriteLine("1. Generate shopping list (and add items to cart) for almost cookable recipes");
                Console.WriteLine("0. Back");
                Console.Write("\nChoice: ");

                var choice = Console.ReadLine();
                if (choice == "1")
                {
                    // If multiple recipes, let user choose which ones
                    if (almostCookable.Count > 1)
                    {
                        Console.WriteLine("\nSelect which recipes to add to cart (comma-separated numbers, e.g., 1,3,5):");
                        for (int i = 0; i < almostCookable.Count; i++)
                        {
                            var missing = _ingredientMatcher.GetMissingIngredients(almostCookable[i], userIngredients);
                            Console.WriteLine($"  {i + 1}. {almostCookable[i].Name} - Missing: {string.Join(", ", missing)}");
                        }
                        Console.Write("\nEnter recipe numbers: ");
                        var selection = Console.ReadLine();
                        
                        if (string.IsNullOrWhiteSpace(selection))
                        {
                            Console.WriteLine("No recipes selected.");
                            Pause();
                            return;
                        }

                        var selectedIndices = selection.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim())
                            .Where(s => int.TryParse(s, out int idx) && idx >= 1 && idx <= almostCookable.Count)
                            .Select(s => int.Parse(s) - 1)
                            .Distinct()
                            .ToList();

                        if (!selectedIndices.Any())
                        {
                            Console.WriteLine("Invalid selection. No recipes added to cart.");
                            Pause();
                            return;
                        }

                        var selectedRecipes = selectedIndices.Select(idx => almostCookable[idx]).ToList();
                        var list = _ingredientMatcher.GenerateShoppingList(selectedRecipes, userIngredients);
                        _shoppingCartManager.AddIngredientsToCart(list);
                        Console.WriteLine($"\nMissing ingredients for {selectedRecipes.Count} recipe(s) have been added to your shopping cart.");
                    }
                    else
                    {
                        // Only one recipe, add it directly
                        var list = _ingredientMatcher.GenerateShoppingList(almostCookable, userIngredients);
                        _shoppingCartManager.AddIngredientsToCart(list);
                        Console.WriteLine("\nMissing ingredients have been added to your shopping cart.");
                    }
                }
            }
            else
            {
                Console.WriteLine("\nNo almost-cookable recipes available. Add more ingredients or new recipes to try again.");
            }

            Pause();
        }

        // === 4. WEEKLY MEAL PLANNER ===
        // === 6. COOK MODE ===
        private void CookMode()
        {
            Console.Write("\nEnter recipe name: ");
            var name = Console.ReadLine();

            var recipe = _recipeManager.GetRecipeByName(name);
            if (recipe == null)
            {
                Console.WriteLine("Recipe not found.");
                Pause();
                return;
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n👨‍🍳 COOK MODE: {recipe.Name}");
            Console.ResetColor();
            Console.WriteLine(new string('=', 60));

            Console.WriteLine("\nIngredients needed:");
            foreach (var ingredient in recipe.Ingredients)
            {
                Console.WriteLine($"  ✓ {ingredient}");
            }

            Console.WriteLine("\n[Press ENTER to start cooking...]");
            Console.ReadLine();

            for (int i = 0; i < recipe.Steps.Count; i++)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nStep {i + 1}/{recipe.Steps.Count}");
                Console.ResetColor();
                Console.WriteLine(new string('-', 60));
                Console.WriteLine($"\n{recipe.Steps[i]}");
                Console.WriteLine(new string('-', 60));

                if (i < recipe.Steps.Count - 1)
                {
                    Console.WriteLine("\n[Press ENTER to continue to next step...]");
                    Console.ReadLine();
                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n\n🎉 Congratulations! Your dish is ready!");
            Console.ResetColor();
            Pause();
        }

        // === SHOPPING CART ===
        private void ShoppingCartMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n=== SHOPPING CART ===\n");
                Console.WriteLine("1. Add recipes to cart");
                Console.WriteLine("2. View current cart");
                Console.WriteLine("3. View ingredient prices (and optionally add one)");
                Console.WriteLine("4. Add a single ingredient to cart");
                Console.WriteLine("0. Back");
                Console.Write("\nChoice: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter recipe names (comma-separated): ");
                        var input = Console.ReadLine();
                        var recipeNames = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                            .Select(r => r.Trim())
                            .ToList();
                        _shoppingCartManager.GenerateShoppingCartForRecipes(recipeNames);
                        WaitForCartMenu();
                        break;
                    case "2":
                        _shoppingCartManager.DisplayCart();
                        WaitForCartMenu();
                        break;
                    case "3":
                        _shoppingCartManager.DisplayIngredientPrices();
                        Console.Write("\nEnter ingredient to add (or press Enter to skip): ");
                        var ingredientToAdd = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(ingredientToAdd))
                        {
                            _shoppingCartManager.AddIngredientsToCart(new[] { ingredientToAdd });
                        }
                        WaitForCartMenu();
                        break;
                    case "4":
                        Console.Write("\nEnter ingredient to add: ");
                        var singleIngredient = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(singleIngredient))
                        {
                            _shoppingCartManager.AddIngredientsToCart(new[] { singleIngredient });
                        }
                        WaitForCartMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("\nInvalid choice.");
                        WaitForCartMenu();
                        break;
                }
            }
        }

        private void WaitForCartMenu()
        {
            Console.WriteLine("\nPress Enter to return to the shopping cart menu...");
            Console.ReadLine();
        }

        // === 10. IMPORT/EXPORT ===
        private void ImportExportMenu()
        {
            Console.Clear();
            Console.WriteLine("\n=== IMPORT/EXPORT RECIPES ===\n");
            Console.WriteLine("1. Export recipes to a file");
            Console.WriteLine("2. Import recipes from a file");
            Console.WriteLine("3. View default recipe storage location");
            Console.WriteLine("0. Back");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("\nEnter destination path (press ENTER for Data/export_recipes.txt): ");
                    var exportInput = Console.ReadLine();
                    var exportPath = ResolveExportPath(exportInput);
                    _recipeManager.ExportRecipes(exportPath);
                    break;
                case "2":
                    Console.WriteLine("\nExpected format per line:");
                    Console.WriteLine("Type|Name|Category|CookingTime|Difficulty|Servings|Calories|Ingredients(comma)|Steps(comma)|DietaryTags(comma)|CreatedDate|ModifiedDate");
                    Console.WriteLine("Example:");
                    Console.WriteLine("DessertRecipe|Banana Bread|Dessert|50|Easy|8|320|2 cups flour,3 bananas|Mash bananas,Add flour|Vegetarian|2025-01-01|2025-01-01");
                    Console.Write("\nEnter import file path (press ENTER for Data/import_recipes.txt): ");
                    var importInput = Console.ReadLine();
                    string importPath;
                    if (string.IsNullOrWhiteSpace(importInput))
                    {
                        importPath = Path.Combine("Data", "import_recipes.txt");
                    }
                    else
                    {
                        importPath = NormalizeUserPath(importInput);
                    }

                    var imported = _recipeManager.ImportRecipes(importPath);
                    Console.WriteLine(imported > 0
                        ? $"\n✓ Imported {imported} recipe(s) from {importPath}"
                        : "\nNo recipes were imported.");
                    break;
                case "3":
                    var fullPath = Path.GetFullPath("Data/recipes.txt");
                    Console.WriteLine($"\nRecipes are stored at: {fullPath}");
                    break;
            }

            Pause();
        }

        private void DisplayExitMessage()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n╔═══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                           ║");
            Console.WriteLine("║            Thank you for using ChefBook!                ║");
            Console.WriteLine("║              Happy Cooking! 🍳👨‍🍳                          ║");
            Console.WriteLine("║                                                           ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine();
        }

        private void Pause()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }

        private static string ResolveExportPath(string? rawInput)
        {
            var defaultPath = Path.Combine("Data", "export_recipes.txt");
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return defaultPath;
            }

            var cleanedInput = rawInput.Trim();
            if (cleanedInput.Length > 1 &&
                ((cleanedInput.StartsWith("\"") && cleanedInput.EndsWith("\"")) ||
                 (cleanedInput.StartsWith("'") && cleanedInput.EndsWith("'"))))
            {
                cleanedInput = cleanedInput.Substring(1, cleanedInput.Length - 2);
            }

            cleanedInput = Environment.ExpandEnvironmentVariables(cleanedInput);
            if (string.IsNullOrWhiteSpace(cleanedInput))
            {
                return defaultPath;
            }

            var looksLikeDirectory = cleanedInput.EndsWith(Path.DirectorySeparatorChar) ||
                                     cleanedInput.EndsWith(Path.AltDirectorySeparatorChar) ||
                                     Directory.Exists(cleanedInput);

            if (looksLikeDirectory)
            {
                return Path.Combine(cleanedInput, "export_recipes.txt");
            }

            if (!Path.HasExtension(cleanedInput))
            {
                return cleanedInput + ".txt";
            }

            return cleanedInput;
        }

        private static string NormalizeUserPath(string rawInput)
        {
            if (string.IsNullOrWhiteSpace(rawInput))
                return rawInput;

            var cleaned = rawInput.Trim();

            // Strip surrounding quotes if user pasted a quoted path
            if (cleaned.Length > 1 &&
                ((cleaned.StartsWith("\"") && cleaned.EndsWith("\"")) ||
                 (cleaned.StartsWith("'") && cleaned.EndsWith("'"))))
            {
                cleaned = cleaned.Substring(1, cleaned.Length - 2);
            }

            cleaned = Environment.ExpandEnvironmentVariables(cleaned);
            return cleaned;
        }
    }
}

