namespace Quiz.Api.Presentation.DTOs.Quiz;

public sealed class SubmitAnswerDto
{
    public required Guid AttemptId { get; init; }
    public required string Answer { get; init; }
}
