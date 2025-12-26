namespace term.suggestions
{
    public static class SuggestionHelper
    {
       
        // Returns a list of words with their scoring based on the matching of characters.
        public static IEnumerable<ScoredWord> GetScoredWord(string term, string[] suggestions)
        { 
            var termSpan = term.AsSpan();
            foreach (var suggestion in suggestions)
            {
                yield return GetNumberOfDifferences(term, suggestion);
            }
        }

        // find matching by subword
        static ScoredWord GetNumberOfDifferences(ReadOnlySpan<char> term, string suggestion)
        {
            if(suggestion.Length < term.Length)
            {
                return new ScoredWord(suggestion, string.Empty, 0);
            }
            var suggestionSpan = suggestion.AsSpan();
            int bestIndex = 0;
            int termLength = term.Length;
            int bestScore = 0;

            for(int i = 0; i <= suggestionSpan.Length - termLength; i++)
            {
                var currentSubWord = suggestionSpan.Slice(i, termLength);
                var currentScore = GetCurrentScore(term, currentSubWord);
                if (currentScore > bestScore)
                {
                    bestScore = currentScore;
                    bestIndex = i;
                }

                if(bestScore == termLength)
                {
                    break; // Score parfait trouvé
                }
            }

            var bestSubWord = bestScore > 0 ? suggestionSpan.Slice(bestIndex, termLength) : string.Empty;
            return new ScoredWord(suggestion, bestSubWord.ToString(), bestScore);

        }

        private static int GetCurrentScore(ReadOnlySpan<char> termSpan, ReadOnlySpan<char> suggestionSpan)
        {
            int score = 0;
            for (int i = 0; i < termSpan.Length; i++)
            {
                if (termSpan[i] == suggestionSpan[i])
                {
                    score++;
                }
            }
            return score;
        }
    }
}
