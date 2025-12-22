namespace term.suggestions
{
    public interface ISuggestionBuilder
    {
        ISuggestionBuilder WithNumberOfSuggestions(int numberOfSuggestions);
        ISuggestionBuilder WithSuggestions(string[] suggestions);
        ISuggestionBuilder WithTerm(string term);
        IEnumerable<ScoredWord> Build();
    }
}
