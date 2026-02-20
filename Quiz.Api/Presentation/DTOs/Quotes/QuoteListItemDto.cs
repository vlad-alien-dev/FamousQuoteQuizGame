namespace Quiz.Api.Contracts.Quotes;

public sealed class QuoteListItemDto
{
    public required int Id { get; init; }
    public required string Text { get; init; }
    public required string AuthorName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}