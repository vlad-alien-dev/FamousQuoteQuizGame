namespace Quiz.Api.Contracts.Quiz;

public sealed class SubmitAnswerDto
{
    public required Guid AttemptId { get; init; }
    public required string Answer { get; init; }
}
