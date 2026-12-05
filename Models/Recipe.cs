using Microsoft.VisualBasic;

namespace RecipeFinder.Models
{
    public class Recipe
    {
        public string? Dish  {get; }
        public string? Category {get; }
        public string? Country {get; }
        public string? Instruction {get; }
        public List<string> Ingredients {get; } = [];
        public List<string> Measures {get; } = [];

        public Recipe(string dish, string category, string country, string instruction, List<string> ingredients, List<string> measures)
        {
            Dish = dish;
            Category = category;
            Country = country;
            Instruction = instruction;
            Ingredients = ingredients;
            Measures = measures;
        }
    }
}