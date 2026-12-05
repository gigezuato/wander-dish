using RecipeFinder.Models;
using RecipeFinder.Services;
using RecipeFinder.Views;

Console.WriteLine("========== RECIPE FINDER ==========");
string dishName;
RecipeService service = new();
while (true)
{
    Console.WriteLine("Enter a dish name: ");
    dishName = Console.ReadLine() ?? "";
    
    if (string.IsNullOrWhiteSpace(dishName))
    {
        Console.WriteLine("Type a valid name!");
        continue;
    }
    
    Console.WriteLine("Searching...");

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

    Console.WriteLine("");
    Console.WriteLine("Search for more recipes? [y/n]");
    string response = Console.ReadLine() ?? "";
    if (response.Trim().Equals("n", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("===================================");
        break;
    }
}
