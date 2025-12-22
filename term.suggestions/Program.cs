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

ISuggestionBuilder builder = new SuggestionBuilder();

IScoringService scoringService = new ScoringService(builder);

var results = scoringService.GetSuggestions(term, suggestions, numberOfSuggestions);


foreach (var result in results)
{
    Console.WriteLine(result);
}


