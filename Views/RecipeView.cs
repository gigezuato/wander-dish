using RecipeFinder.Models;

namespace RecipeFinder.Views
{
    public static class RecipeView
    {
        public static void ShowRecipe(Recipe recipe)
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Meal: {recipe.Dish}");
            Console.WriteLine($"Category: {recipe.Category}");
            Console.WriteLine($"Country: {recipe.Country}");

            for(int i = 0; i < recipe.Ingredients.Count; i++)
                {
                    if(string.IsNullOrEmpty(recipe.Ingredients[i]))
                        continue;
                    if(recipe.Measures.Count <= i)
                        break;

                    if(string.IsNullOrEmpty(recipe.Measures[i]))
                            Console.WriteLine($"- {recipe.Ingredients[i]}");
                    else
                        Console.WriteLine($"- {recipe.Measures[i]} of {recipe.Ingredients[i]}");
                }
            Console.WriteLine($"Instructions: {recipe.Instruction}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}