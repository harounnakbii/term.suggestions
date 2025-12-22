namespace term.suggestions
{
    public static class SuggestionHelper
    {
        // Returns a list of words with their scoring based on the matching of characters.
        public static IEnumerable<ScoredWord> GetScoredWord(string term, string[] suggestions)
        {
            foreach (var suggestion in suggestions)
            {
                yield return GetNumberOfDifferences(term, suggestion, suggestion, new ScoredWord(term, string.Empty, 0));
            }
        }

        // find matching by subword
        static ScoredWord GetNumberOfDifferences(string term, string origne, string suggestion, ScoredWord bestScoredSubWord)
        {
            if (suggestion.Length < term.Length)
            {
                if (origne.Length < term.Length)
                {
                    return new ScoredWord(term, origne, 0);
                }
                return bestScoredSubWord;
            }

            ScoredWord currentScoredWord = GetCurrentScoredword(term, origne, suggestion);

            if (currentScoredWord.Score > bestScoredSubWord.Score)
            {
                bestScoredSubWord = currentScoredWord;
            }

            return GetNumberOfDifferences(term, origne, suggestion.Substring(1, suggestion.Length - 1), bestScoredSubWord);
        }

        private static ScoredWord GetCurrentScoredword(string term, string origne, string suggestion)
        {
            var currentSubWord = suggestion.Substring(0, term.Length);
            var currentScore = GetCurrentScore(term, currentSubWord);

            var currentScoredWord = new ScoredWord(origne, currentSubWord, currentScore);
            return currentScoredWord;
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
