using Microsoft.VisualBasic;

namespace WanderDish.Models
{
    public class Recipe
    {
        public string? Dish  {get; }
        public string? Category {get; }
        public string? Country {get; }
        public string? Instruction {get; }
        public string? ImageUrl {get; }
        public string? YoutubeUrl {get; }
        public List<string> Ingredients {get; } = [];
        public List<string> Measures {get; } = [];

        public Recipe(string dish, string category, string country, string instruction, string imageUrl, string youtubeUrl, List<string> ingredients, List<string> measures)
        {
            Dish = dish;
            Category = category;
            Country = country;
            Instruction = instruction;
            Ingredients = ingredients;
            Measures = measures;
            ImageUrl = imageUrl;
            YoutubeUrl = youtubeUrl;
        }
    }
}