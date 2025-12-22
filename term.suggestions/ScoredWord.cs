namespace term.suggestions
{
    // NOTE: use record to preserve immutability and value-based equality
    public record ScoredWord(string Word, string matchedSubWord, int Score);
}
