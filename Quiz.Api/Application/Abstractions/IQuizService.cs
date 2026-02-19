using Quiz.Api.DTOs.Quiz;
using Quiz.Api.Domain.Enums;

namespace Quiz.Api.Application.Abstractions;

public interface IQuizService
{
    Task<QuizQuestionDto> GetNextAsync(Guid userId, QuizMode mode);
    Task<AnswerResultDto> SubmitAnswerAsync(SubmitAnswerDto dto);
}
