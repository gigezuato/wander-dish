import { useState } from "react";
import type { Recipe } from "./models";
import { searchRecipe } from "./services/recipeService";

function App() {
    const [dishName, setDishName] = useState<string>("");
    const [recipe, setRecipe] = useState<Recipe | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState<boolean>(false);

    async function handleSearch(event: React.SubmitEvent<HTMLFormElement>){
        event.preventDefault();
        setLoading(true);
        setError(null);
        try{
            const result = await searchRecipe(dishName);
            setRecipe(result.recipe);
            setError(result.error);

        }
        finally{
            setLoading(false);
        }
    }

    return(
            <main>
                <header>
                    <h1>
                        WanderDish
                    </h1>
                </header>
                <form onSubmit={handleSearch}>
                        <label>
                            Enter a dish name:
                        </label>
                        <input 
                            value={dishName}
                            onChange={(e) => setDishName(e.target.value)}
                        />
                        <button disabled={loading} type="submit">
                            Search
                        </button>
                        {loading && <p>Loading...</p>}
                        {error && <p>{error}</p>}
                    </form>
                    {recipe && <article>
                            <h2>Dish: {recipe.dish}</h2>
                            <p>Category: {recipe.category}</p>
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
                            </section>
                            <section>
                                <h3>Instructions</h3>
                                <p>{recipe.instruction}</p>
                            </section>
                        </article>}
            </main>
        )
}

export default App
