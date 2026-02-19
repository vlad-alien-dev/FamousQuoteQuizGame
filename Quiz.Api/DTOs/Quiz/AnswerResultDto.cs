namespace Quiz.Api.Contracts.Quiz;

public sealed class AnswerResultDto
{
    public required bool IsCorrect { get; init; }
    public required string Message { get; init; }
    public required string CorrectAuthor { get; init; }
}
