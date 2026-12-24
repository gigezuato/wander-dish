import type {Recipe} from "../models";

export interface RecipeCardProps{
	recipe: Recipe;
}

export default function RecipeCard({recipe} : RecipeCardProps){
    return(
            <article>
                <h2>Dish: {recipe.dish}</h2>
                <p>Category: {recipe.category}</p>
                <p>Country: {recipe.country}</p>
                <section>
                <h3>Ingredients</h3>
                <ul>
                    {recipe.ingredients.map((ingredient, index) => {
                        const measure = recipe.measures?.[index]?.trim() ?? "";

                        return (
                            <li key={index}>
                                {measure ? `${measure} of ${ingredient}` : ingredient}
                            </li>
                        );
                    })}
                </ul>
            </section><section>
                    <h3>Instructions</h3>
                    <p>{recipe.instruction}</p>
            </section>
        </article>              
    )
}