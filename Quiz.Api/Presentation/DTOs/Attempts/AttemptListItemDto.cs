using Quiz.Api.Domain.Enums;

namespace Quiz.Api.Contracts.Attempts;

public sealed class AttemptListItemDto
{
    public required Guid Id { get; init; }

    public required Guid UserId { get; init; }
    public required string UserName { get; init; }
    public required string UserEmail { get; init; }

    public required int QuoteId { get; init; }
    public required string QuoteText { get; init; }
    public required string CorrectAuthor { get; init; }

    public required QuizMode Mode { get; init; }
    public required string Answer { get; init; }
    public required bool IsCorrect { get; init; }

    public required DateTime PresentedAtUtc { get; init; }
    public required DateTime AnsweredAtUtc { get; init; }
}