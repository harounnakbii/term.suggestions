using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using term.suggestions;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddTransient<ISuggestionBuilder, SuggestionBuilder>();
builder.Services.AddTransient<IScoringService, ScoringService>();

// Configuration JSON
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:56131")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowAngular");
    app.MapOpenApi();
}

var suggestionsApi = app.MapGroup("/suggestions");

suggestionsApi.MapPost("/{term}", Results<Ok<string[]>, NotFound> (string term, [FromQuery] int numberOfChoices, [FromBody] string[] suggestions, [FromServices] IScoringService service) =>
{
    var results = service.GetSuggestions(term, suggestions, numberOfChoices).ToArray();
    return TypedResults.Ok(results);
})
    .WithName("SearchChoicesByTerm")
    .WithSummary("Rechercher les choix selon le score.")
    .Produces<string[]>(StatusCodes.Status200OK);

app.Run();

// ===== JSON SOURCE GENERATION CONTEXT =====
[JsonSerializable(typeof(ScoredWord))]
[JsonSerializable(typeof(List<ScoredWord>))]
[JsonSerializable(typeof(string[]))]
[JsonSerializable(typeof(Dictionary<string, string>))]
partial class AppJsonSerializerContext : JsonSerializerContext
{
}