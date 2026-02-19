using Microsoft.AspNetCore.Mvc;
using Quiz.Api.Application.Abstractions;
using Quiz.Api.Domain.Enums;
using Quiz.Api.Presentation.DTOs.Quiz;

namespace Quiz.Api.Controllers;

[ApiController]
[Route("api/quiz")]
public sealed class QuizController : ControllerBase
{
    private readonly IQuizService _quiz;

    public QuizController(IQuizService quiz) => _quiz = quiz;

    [HttpGet("next")]
    public async Task<ActionResult<QuizQuestionDto>> Next([FromQuery] Guid userId, [FromQuery] QuizMode mode = QuizMode.Binary)
    {
        var q = await _quiz.GetNextAsync(userId, mode);
        return Ok(q);
    }

    [HttpPost("answer")]
    public async Task<ActionResult<AnswerResultDto>> Answer([FromBody] SubmitAnswerDto dto)
    {
        var result = await _quiz.SubmitAnswerAsync(dto);
        return Ok(result);
    }
}
