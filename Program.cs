using RecipeFinder.Services;
using RecipeFinder.Views;

RecipeService service = new();
MenuView menu = new();

while (true)
{
    int option = menu.ShowMenu();
    switch (option)
    {
        case 1:
            while (true)
            {
                string dishName = menu.ShowSearchDishByName();
                Console.WriteLine("Searching...");
                Console.WriteLine("");
                try
                {
                    var recipe = await service.GetRecipe(dishName);
                    if(recipe == null)
                        Console.WriteLine("Recipe not found!");
                    else
                        RecipeView.ShowRecipe(recipe);
                }
                catch (Exception exception)
                {
                    Console.WriteLine($"Error: {exception.Message}");
                }

                Console.WriteLine("Search for more recipes? [y/n]");
                string response = Console.ReadLine() ?? "";
                if (response.Trim().Equals("n", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("===================================");
                    break;
                }
            }
            
            break;
        case 0:
            Console.WriteLine("Exiting...");
            return;
    }
}

