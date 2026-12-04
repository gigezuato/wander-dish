using RecipeFinder.Models;
using RecipeFinder.Services;

Console.WriteLine("========== RECIPE FINDER ==========");
string dishName;
RecipeService service = new RecipeService();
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
    
    var result = await service.GetRecipe(dishName);
    if(result == null)
        Console.WriteLine("Recipe not found!");
    else
        Recipe.ShowRecipe(result);
    
    Console.WriteLine("");
    Console.WriteLine("Search for more recipes? [y/n]");
    string response = Console.ReadLine() ?? "";
    if (response.Trim().Equals("n", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("===================================");
        break;
    }
}
