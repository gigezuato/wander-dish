import type { Recipe, SearchRecipeResult } from "../models";

const url = "http://localhost:5000/recipes?d=";

export async function searchRecipe(dishName: string): Promise<SearchRecipeResult>{
	const result: SearchRecipeResult = { recipe: null, error: null };

	try{
		const response = await fetch(`${url}${encodeURIComponent(dishName)}`);
		if(!response.ok){
			if (response.status === 400){
				result.error = "Invalid dish name!";
			}
	 		else if (response.status === 404){
				result.error = "Recipe not found!";
			}
			else{
				result.error = "Error in get data!";
			}
			result.recipe = null;
			return result;
		}
		
		result.recipe = await response.json();
		result.error = null;
		return result;
	}
	catch(error){
		result.error = error instanceof Error ? error.message : "Unexpected error";
		return result;
	}
	
}