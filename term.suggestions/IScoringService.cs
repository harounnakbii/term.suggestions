namespace term.suggestions
{
    public interface IScoringService
    {
        IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions );
    }
}
