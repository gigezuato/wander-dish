import { useState } from "react";
import type { Recipe } from "./models";
import { searchRecipe } from "./services/recipeService";
import RecipeCard from "./components/RecipeCard";

function App() {
    const [dishName, setDishName] = useState<string>("");
    const [recipe, setRecipe] = useState<Recipe | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState<boolean>(false);

    async function handleSearch(event: React.SubmitEvent<HTMLFormElement>){
        event.preventDefault();

        const cleanedName = dishName.trim();
        if (!cleanedName) {
            setError("Please enter a dish name.");
            setRecipe(null);
            return;
        }

        setLoading(true);
        setError(null);
        try{
            const result = await searchRecipe(cleanedName);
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
                    <h1>WanderDish</h1>
                </header>
                <form onSubmit={handleSearch}>
                        <label htmlFor="dishName">Enter a dish name: </label>
                        <input id="dishName" required value={dishName} onChange={(e) => setDishName(e.target.value)}/>
                        <button disabled={loading} type="submit">Search </button>
                        {loading && <p>Loading...</p>}
                        {error && <p>{error}</p>}
                    </form>
                    {recipe &&<RecipeCard recipe={recipe} />}
            </main>
        )
}

export default App
