namespace Quiz.Api.DTOs.Quiz;

public sealed class AnswerResultDto
{
    public required bool IsCorrect { get; init; }
    public required string Message { get; init; }
    public required string CorrectAuthor { get; init; }
}
