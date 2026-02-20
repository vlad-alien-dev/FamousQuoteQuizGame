using Quiz.Api.Contracts.Common;
using Quiz.Api.Domain.Enums;

namespace Quiz.Api.Contracts.Attempts;

public sealed class AttemptListQuery : ListQuery
{
    public Guid? UserId { get; init; }
    public int? QuoteId { get; init; }
    public QuizMode? Mode { get; init; }
    public bool? IsCorrect { get; init; }

    public DateTime? FromUtc { get; init; }
    public DateTime? ToUtc { get; init; }

    // Optional: include not-yet-answered attempts (normally you'd hide these)
    public bool IncludeUnanswered { get; init; } = false;
}