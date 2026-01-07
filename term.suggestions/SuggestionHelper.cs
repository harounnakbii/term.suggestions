namespace term.suggestions
{
    public static class SuggestionHelper
    {
        // Returns a list of words with their scoring based on the matching of characters.
        public static IEnumerable<ScoredWord> GetScoredWord(string term, string[] suggestions)
        {
            foreach (var suggestion in suggestions)
            {
                yield return GetBestScoredWord(term, suggestion);
            }
        }

        // find matching by subword
        static ScoredWord GetBestScoredWord(string term, string suggestion)
        {
            if(suggestion.Length < term.Length)
            {
                return new ScoredWord(suggestion, string.Empty, 0);
            }

            var bestIdex = 0;
            int termLength = term.Length;
            int bestScore = 0;

            for (int i = 0; i <= suggestion.Length - termLength; i++)
            {
                var subWord = suggestion.Substring(i, termLength);
                var currentScore = GetCurrentScore(term, subWord);
                if (currentScore > bestScore)
                {
                    bestScore = currentScore;
                    bestIdex = i;
                }

                if(bestScore == termLength)
                {
                    break; // perfect score foundà
                }
            }

            var bestSubWord = bestScore > 0 ? suggestion.Substring(bestIdex, termLength) : string.Empty;
            return new ScoredWord(suggestion, bestSubWord, bestScore);
        }

        static int  GetCurrentScore(string term, string suggestion)
        {
            var currentScore = 0;
            for (int i = 0; i < term.Length; i++)
            {
                if (term[i] == suggestion[i])
                {
                    currentScore++;
                }
            }
            return currentScore;
        }
    }
}
