export function getYoutubeEmbedUrl(youtubeUrl: string | null | undefined): string | null{
    if(youtubeUrl == null || youtubeUrl == "")
        return null;

    try{
        const url = new URL(youtubeUrl);

        if(url.protocol !== "https:" || (url.hostname !== "www.youtube.com" && url.hostname !== "youtube.com"))
            return null;

        const v = url.searchParams.get("v");
        if(v == null)
            return null;
        if(!(/^[A-Za-z0-9_-]{11}$/.test(v)))
            return null;

        return "https://www.youtube.com/embed/" + v;
    }
    catch{
        return null;
    }
    
}