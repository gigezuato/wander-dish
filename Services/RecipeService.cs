using System.Net.Http;
using System.Text.Json.Nodes;
using RecipeFinder.Models;
namespace RecipeFinder.Services
{
    public class RecipeService
    {
        private readonly string url = "https://www.themealdb.com/api/json/v1/1/search.php?s=";
        private readonly HttpClient _httpClient;

        public RecipeService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<Recipe?> GetRecipe(string dishName)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"{url}{dishName}");
            if (response.IsSuccessStatusCode)
            {
                Recipe recipe = new Recipe();
                string jsonString = await response.Content.ReadAsStringAsync();
                var jsonObject = JsonObject.Parse(jsonString);
                
                if(jsonObject["meals"][0] == null)
                {
                    return null;
                }

                recipe.dish = jsonObject["meals"][0]["strMeal"]?.ToString();
                recipe.category = jsonObject["meals"][0]["strCategory"]?.ToString();
                recipe.country = jsonObject["meals"][0]["strCountry"]?.ToString();
                recipe.instruction = jsonObject["meals"][0]["strInstructions"]?.ToString();

                for(int i = 1; i <=20; i++)
                {
                    if(jsonObject["meals"][0][$"strIngredient{i}"] == null)
                        break;
                    if(jsonObject["meals"][0][$"strIngredient{i}"].ToString() == "")
                        break;

                    recipe.ingredients.Add(jsonObject["meals"][0][$"strIngredient{i}"].ToString());
                }

                for(int i = 1; i <=20; i++)
                {
                    if(string.IsNullOrEmpty(jsonObject["meals"][0][$"strMeasure{i}"]?.ToString()))
                        break;

                    recipe.measures.Add(jsonObject["meals"][0][$"strMeasure{i}"]?.ToString());
                }

                return recipe;
                
            }
            else
            {
                Console.WriteLine("Error in get data!");
                return null;
            }
        }
    }
}

