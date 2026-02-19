using Quiz.Api.Domain.Enums;

namespace Quiz.Api.Presentation.DTOs.Quiz;

public sealed class QuizQuestionDto
{
    public required Guid AttemptId { get; init; }
    public required int QuoteId { get; init; }
    public required string QuoteText { get; init; }
    public required QuizMode Mode { get; init; }

    // Binary: options = ["Yes", "No"], and ProposedAuthorName is set
    // MultipleChoice: options = [author1, author2, author3], ProposedAuthorName is null
    public required List<string> Options { get; init; }
    public string? ProposedAuthorName { get; init; }
}
