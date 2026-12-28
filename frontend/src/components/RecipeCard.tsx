import type {Recipe} from "../models";

export interface RecipeCardProps{
	recipe: Recipe;
}

export default function RecipeCard({recipe} : RecipeCardProps){
    return(
            <article className="recipe-card">
                <h2 className="recipe-name">{recipe.dish}</h2>
                <p className="recipe-info">Category: {recipe.category}</p>
                <p className="recipe-info">Country: {recipe.country}</p>
                <section>
                <h3>Ingredients</h3>
                <ul className="ingredients">
                    {recipe.ingredients.map((ingredient, index) => {
                        const measure = recipe.measures?.[index]?.trim() ?? "";

                        return (
                            <li key={index}>
                                {measure ? `${measure} of ${ingredient}` : ingredient}
                            </li>
                        );
                    })}
                </ul>
            </section>
            <section>
                    <h3>Instructions</h3>
                    <ol className="instructions">
                        {(recipe.instruction ?? "").split(/\r?\n+/).map(instruction => instruction.trim()).filter(instruction => instruction !== "" && !(/^(step\s+)?\d+$/i.test(instruction))).map((instruction, index) => {

                        return (
                            <li key={index}>
                                {instruction}
                            </li>
                        );
                    })}
                    </ol>
            </section>
        </article>              
    )
}