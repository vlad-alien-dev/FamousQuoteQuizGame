namespace Quiz.Api.Contracts.Quotes;

public sealed class UpsertQuoteDto
{
    public required string Text { get; init; }
    public required string AuthorName { get; init; }
}