using Microsoft.VisualBasic;

namespace RecipeFinder.Models
{
    public class Recipe
    {
        public string dish {get; set;}
        public string category {get;set;}
        public string country {get; set;}
        public string instruction {get;set;}
        public List<string> ingredients {get; set;} = new List<string>();
        public List<string> measures {get;set;} = new List<string>();

        public static void ShowRecipe(Recipe recipe)
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Meal: {recipe.dish}");
            Console.WriteLine($"Category: {recipe.category}");
            Console.WriteLine($"Country: {recipe.country}");
            for(int i = 0; i < recipe.ingredients.Count; i++)
                {
                    if(string.IsNullOrEmpty(recipe.ingredients[i]))
                        continue;
                    if(string.IsNullOrEmpty(recipe.measures[i]))
                        Console.WriteLine($"- {recipe.ingredients[i]}");
                    else
                        Console.WriteLine($"- {recipe.measures[i]} of {recipe.ingredients[i]}");
                }
            Console.WriteLine($"Instructions: {recipe.instruction}");
            Console.WriteLine("--------------------------------------------------");
        }

    }
}