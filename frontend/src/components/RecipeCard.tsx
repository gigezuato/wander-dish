import type {Recipe} from "../models";
import { MapPin } from "lucide-react";
import { getYoutubeEmbedUrl } from "../utils/youtubeUtils";

export interface RecipeCardProps{
	recipe: Recipe;
}

export default function RecipeCard({recipe} : RecipeCardProps){
    const embedUrl = getYoutubeEmbedUrl(recipe.youtubeUrl);

    return(
            <article className="recipe-card">
                {(recipe.imageUrl && recipe.dish) && <img src={recipe.imageUrl} alt={recipe.dish} className="recipe-image" />}
                <h2 className="recipe-name">{recipe.dish}</h2>
                {(recipe.country || recipe.category) && (<div className="recipe-meta">
                    {recipe.country && <MapPin className="location-icon" aria-hidden="true" />}
                    {recipe.country && <span className="recipe-info">{recipe.country}</span>}
                    {recipe.country && recipe.category && <span className="recipe-info">·</span>}
                    {recipe.category && <span className="recipe-info">{recipe.category}</span>}
                </div>)}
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
            {embedUrl && (
                <section>
                    <h3>Tutorial video</h3>
                    <iframe src={embedUrl} title="Video tutorial" className="video-player" loading="lazy" allowFullScreen/>
                </section>)}    
        </article>              
    )
}