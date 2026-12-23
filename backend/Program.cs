using WanderDish.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options =>
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173").WithMethods("GET");
    })
);

builder.Services.AddScoped<RecipeService>();

var app = builder.Build();

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

app.MapGet("/recipes", async (string? d, RecipeService service) =>
{
    try
    {
        if(string.IsNullOrWhiteSpace(d))
        return Results.BadRequest("Invalid dish name!");

        var recipe = await service.GetRecipe(d);

        if(recipe == null)
            return Results.NotFound("Recipe not found!");
        
        return Results.Ok(recipe);
    }
    catch (Exception exception)
    {
        Console.WriteLine($"Error: {exception}");
        return Results.Problem("Error!");
    }
    
});

app.Run();