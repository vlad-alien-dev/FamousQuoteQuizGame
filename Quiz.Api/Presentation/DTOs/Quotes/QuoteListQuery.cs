using Quiz.Api.Contracts.Common;

namespace Quiz.Api.Presentation.DTOs.Quotes
{
    public sealed class QuoteListQuery : ListQuery
    {
        public string? Author { get; init; }
        public string? Text { get; init; }
    }
}
