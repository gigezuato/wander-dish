export interface Recipe {
	dish?: string | null;
	category?: string | null;
	country?: string | null;
	instruction?: string | null;
	imageUrl?: string | null;
	youtubeUrl?: string | null;
	ingredients: string [];
	measures: string [];
}

export type SearchRecipeResult = { recipe: Recipe | null; error: string | null };