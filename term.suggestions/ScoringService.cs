namespace term.suggestions
{
    public class ScoringService : IScoringService
    {
        private readonly ISuggestionBuilder _builder;
        public ScoringService(ISuggestionBuilder builder)
        {
            _builder = builder;
        }
        public IEnumerable<string> GetSuggestions(string term, IEnumerable<string> choices, int numberOfSuggestions)
        {
            ValidateInputs(term, choices, numberOfSuggestions);

            var filtredChoices = FilterAndScoreChoices(term, choices.Distinct(), numberOfSuggestions);
            return filtredChoices;
        }

        private IEnumerable<string> FilterAndScoreChoices(string term, IEnumerable<string> choices, int numberOfSuggestions)
        {
            var filtredChoices = new List<string>();
            var results = _builder
                 .WithTerm(term)
                 .WithSuggestions(choices.ToArray())
                 .WithNumberOfSuggestions(numberOfSuggestions)
                 .Build();

            if (results != null)
            {
                filtredChoices = results.Select(r => r.Word).ToList();
            }
            return filtredChoices;
        }
        private void ValidateInputs(string term, IEnumerable<string> choices, int numberOfSuggestions)
        {
            // NOTE : we can create a specific validator class to handle all validations
            if (string.IsNullOrEmpty(term))
            { // NOTE : we can create custom exception classes to more specific exception handling
                throw new ArgumentNullException(nameof(term));
            }
            if (choices == null || !choices.Any())
            {
                throw new ArgumentNullException(nameof(choices));
            }
            if (numberOfSuggestions <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(numberOfSuggestions), "Number of suggestions must be greater than zero.");
            }
        }
    }
}
