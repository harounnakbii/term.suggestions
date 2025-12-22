namespace term.suggestions
{
    public class SuggestionBuilder : ISuggestionBuilder
    {
        private string? _term;
        private string[]? _suggestions;
        private int _numberOfSuggestions;

        public ISuggestionBuilder WithTerm(string term)
        {
            _term = term;
            return this;
        }
        public ISuggestionBuilder WithSuggestions(string[] suggestions)
        {
            _suggestions = suggestions;
            return this;
        }
        public ISuggestionBuilder WithNumberOfSuggestions(int numberOfSuggestions)
        {
            _numberOfSuggestions = numberOfSuggestions;
            return this;
        }

        public IEnumerable<ScoredWord> Build()
        {
            if(string.IsNullOrEmpty(_term) || _suggestions == null)
            {
                return new List<ScoredWord>();
            }

            var termToUse = _term.ToLower();
            var suggestionsToUse = Array.ConvertAll(_suggestions, s => s.ToLower());
            var termWithScore = SuggestionHelper.GetScoredWord(termToUse, suggestionsToUse);
            var results = termWithScore
                .Where(x => x.Score != 0)
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.Word.Length)
                .ThenBy(x => x.Word)
                .Take(_numberOfSuggestions)
                .ToList();
            return results;
        }
    }
}
