using term.suggestions;

string term = "gros";

string[] suggestions = new string[]
{
    "gros",
    "gras",
    "graisse",
    "agres023sif",
    "go",
    "ros",
    "gro"
};

int numberOfSuggestions = 2;

ISuggestionBuilder builder = new SuggestionBuilder()
    .WithTerm(term)
    .WithSuggestions(suggestions)
    .WithNumberOfSuggestions(numberOfSuggestions);

IScoringService scoringService = new ScoringService(builder);

var results = scoringService.GetSuggestions(term, suggestions, numberOfSuggestions);


foreach (var result in results)
{
    Console.WriteLine(result);
}


