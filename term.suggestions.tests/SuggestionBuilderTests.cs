namespace term.suggestions.tests
{
    public class SuggestionBuilderTests
    {
        [Theory]
        [InlineData("gros", new string[] {    "gros",
            "gras",
            "graisse",
            "agres023sif",
            "go",
            "ros",
            "gro"}, 1, new string[] {  "gros"}),
        InlineData("gros", new string[] {
            "graisse",
            "agres023sif",
            "go",
            "ros",
            "gro"}, 2, new string[] { "agres023sif", "graisse"
            }),
        InlineData("gros", new string[] {
            "agres023sif",
            "ares",
            "ros",
            "gro"}, 2, new string[] { "agres023sif", "ares"
            }),
        InlineData("gros", new string[] {
            "gros",
            "agrosssssssss",
            "gras",
            "gro"}, 2, new string[] { "gros", "agrosssssssss"
            }),
         InlineData("gros", new string[] {
            "gros",
            "agrosssssssss",
            "gras",
            "eeeeerox"}, 3, new string[] { "gros", "agrosssssssss", "gras"
            }),
            InlineData("gras", new string[] {
            "gros",
            "agrosssssssss",
            "gras",
            "eeeeerox"}, 2, new string[] { "gras", "gros"
            }),
            ]

        public void When_Bulding_Suggstion_Should_Have_Expected_Results(string term, string[] suggetions, int numberOfSuggestions, string[] exptedResults)
        {
            // Arrange
            var builder = new SuggestionBuilder()
                .WithTerm(term)
                .WithSuggestions(suggetions)
                .WithNumberOfSuggestions(numberOfSuggestions);

            // Act
            var results = builder.Build();

            // Assert
            Assert.Equal(exptedResults, results.Select(r => r.Word).ToArray());
        }
    }
}
