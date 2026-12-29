using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using WanderDish.Models;
namespace WanderDish.Services
{
    public class RecipeService
    {
        private readonly string url = "https://www.themealdb.com/api/json/v1/1/search.php?s=";
        private readonly HttpClient _httpClient;
        private readonly int MaxIngredients = 20;

        public RecipeService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<Recipe?> GetRecipe(string dishName)
        {
            string dish, category, country, instruction, imageUrl, youtubeUrl;
            List<string> ingredients = [], measures = [];
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"{url}{dishName}");

                if (response.IsSuccessStatusCode)
                {
                
                    string jsonString = await response.Content.ReadAsStringAsync();
                    var jsonObject = JsonNode.Parse(jsonString);
                    
                    if(jsonObject?["meals"]?[0] == null)
                    {
                        return null;
                    }

                    dish = (jsonObject["meals"]?[0]?["strMeal"] ?? "").ToString();
                    category = (jsonObject["meals"]?[0]?["strCategory"] ?? "").ToString();
                    country = (jsonObject["meals"]?[0]?["strCountry"] ?? "").ToString();
                    instruction = (jsonObject["meals"]?[0]?["strInstructions"] ?? "").ToString();
                    imageUrl = (jsonObject["meals"]?[0]?["strMealThumb"] ?? "").ToString();
                    youtubeUrl = (jsonObject["meals"]?[0]?["strYoutube"] ?? "").ToString();

                    for(int i = 1; i <= MaxIngredients; i++)
                    {
                        if(jsonObject["meals"]?[0]?[$"strIngredient{i}"] == null)
                            break;
                        if((jsonObject["meals"]?[0]?[$"strIngredient{i}"] ?? "").ToString() == "")
                            break;

                        ingredients.Add((jsonObject["meals"]?[0]?[$"strIngredient{i}"] ?? "").ToString());
                    }

                    for(int i = 1; i <= MaxIngredients; i++)
                    {
                        if(string.IsNullOrEmpty(jsonObject["meals"]?[0]?[$"strMeasure{i}"]?.ToString()))
                            break;

                        measures.Add((jsonObject["meals"]?[0]?[$"strMeasure{i}"] ?? "").ToString());
                    }

                    Recipe recipe = new Recipe(dish, category, country, instruction, imageUrl, youtubeUrl,ingredients, measures);

                    return recipe;
                
                }
                else
                {
                    Console.WriteLine("Error in get data!");
                    return null;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Error: {exception.Message}");
                throw;
            }
        }
    }
}

