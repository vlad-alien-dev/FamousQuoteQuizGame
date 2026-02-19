using Quiz.Api.Domain.Enums;
using Quiz.Api.Presentation.DTOs.Quiz;

namespace Quiz.Api.Application.Abstractions;

public interface IQuizService
{
    Task<QuizQuestionDto> GetNextAsync(Guid userId, QuizMode mode);
    Task<AnswerResultDto> SubmitAnswerAsync(SubmitAnswerDto dto);
}
