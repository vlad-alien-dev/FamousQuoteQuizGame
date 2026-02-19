using Microsoft.EntityFrameworkCore;
using Quiz.Api.Application.Abstractions;
using Quiz.Api.Common.Exceptions;
using Quiz.Api.Domain.Entities;
using Quiz.Api.Domain.Enums;
using Quiz.Api.Infrastructure.Persistence;
using Quiz.Api.Presentation.DTOs.Quiz;

namespace Quiz.Api.Application.Quiz;

public sealed class QuizService : IQuizService
{
    private readonly AppDbContext _db;
    private readonly Random _random = new(); // fine for assignment; can improve later

    public QuizService(AppDbContext db) => _db = db;

    public async Task<QuizQuestionDto> GetNextAsync(Guid userId, QuizMode mode)
    {
        var userExists = await _db.Users.AnyAsync(u => u.Id == userId && !u.IsDisabled);
        if (!userExists)
            throw new NotFoundException("User not found or disabled.");

        // Prefer unseen quotes for this user
        var seenQuoteIds = _db.Attempts
            .Where(a => a.UserId == userId)
            .Select(a => a.QuoteId);

        IQueryable<Quote> pickFrom = _db.Quotes
            .Where(q => !seenQuoteIds.Contains(q.Id));

        var count = await pickFrom.CountAsync();

        // Fallback: if user has seen everything, pick from all quotes
        if (count == 0)
        {
            pickFrom = _db.Quotes;
            count = await pickFrom.CountAsync();
        }

        if (count == 0)
            throw new NotFoundException("No quotes available.");

        // Provider-safe "random": pick a random index, then Skip in a stable ordering
        var index = _random.Next(count);

        var quote = await pickFrom
            .OrderBy(q => q.Id)
            .Skip(index)
            .FirstAsync();

        var attempt = new Attempt
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            QuoteId = quote.Id,
            Mode = mode,
            PresentedAtUtc = DateTime.UtcNow,
            Answer = string.Empty,
            IsCorrect = false,
            AnsweredAtUtc = DateTime.MinValue
        };

        if (mode == QuizMode.Binary)
        {
            var proposeCorrect = _random.Next(2) == 0;
            var proposed = proposeCorrect
                ? quote.AuthorName
                : await GetRandomWrongAuthorAsync(quote.AuthorName);

            attempt.ProposedAuthorName = proposed;

            _db.Attempts.Add(attempt);
            await _db.SaveChangesAsync();

            return new QuizQuestionDto
            {
                AttemptId = attempt.Id,
                QuoteId = quote.Id,
                QuoteText = quote.Text,
                Mode = mode,
                ProposedAuthorName = proposed,
                Options = new List<string> { "Yes", "No" }
            };
        }

        var wrong1 = await GetRandomWrongAuthorAsync(quote.AuthorName);
        var wrong2 = await GetRandomWrongAuthorAsync(quote.AuthorName, exclude: new[] { wrong1 });

        var options = new List<string> { quote.AuthorName, wrong1, wrong2 }
            .OrderBy(_ => _random.Next())
            .ToList();

        attempt.OptionsCsv = string.Join(",", options);

        _db.Attempts.Add(attempt);
        await _db.SaveChangesAsync();

        return new QuizQuestionDto
        {
            AttemptId = attempt.Id,
            QuoteId = quote.Id,
            QuoteText = quote.Text,
            Mode = mode,
            Options = options
        };
    }


    public async Task<AnswerResultDto> SubmitAnswerAsync(SubmitAnswerDto dto)
    {
        var attempt = await _db.Attempts
            .Include(a => a.Quote)
            .FirstOrDefaultAsync(a => a.Id == dto.AttemptId);

        if (attempt is null)
            throw new NotFoundException("Attempt not found.");

        if (attempt.AnsweredAtUtc != DateTime.MinValue)
            throw new ConflictException("Attempt already answered.");

        var correctAuthor = attempt.Quote.AuthorName;
        bool isCorrect;

        if (attempt.Mode == QuizMode.Binary)
        {
            if (attempt.ProposedAuthorName is null)
                throw new ArgumentException("Invalid attempt state (missing proposed author).");

            var normalized = dto.Answer.Trim().ToLowerInvariant();
            if (normalized is not ("yes" or "no"))
                throw new ArgumentException("Answer must be 'Yes' or 'No'.");

            var proposedIsCorrect = attempt.ProposedAuthorName == correctAuthor;
            isCorrect = (normalized == "yes" && proposedIsCorrect) || (normalized == "no" && !proposedIsCorrect);
        }
        else
        {
            // Multiple choice: answer is the selected author string
            isCorrect = string.Equals(dto.Answer.Trim(), correctAuthor, StringComparison.Ordinal);
        }

        attempt.Answer = dto.Answer.Trim();
        attempt.IsCorrect = isCorrect;
        attempt.AnsweredAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return new AnswerResultDto
        {
            IsCorrect = isCorrect,
            CorrectAuthor = correctAuthor,
            Message = isCorrect
                ? "Correct! Good job."
                : $"Sorry, you are wrong! The right answer is: {correctAuthor}"
        };
    }

    private async Task<string> GetRandomWrongAuthorAsync(string correctAuthor, IEnumerable<string>? exclude = null)
    {
        var excluded = new HashSet<string>(StringComparer.Ordinal) { correctAuthor };
        if (exclude is not null)
            foreach (var e in exclude) excluded.Add(e);

        var authors = await _db.Quotes
            .Select(q => q.AuthorName)
            .Distinct()
            .Where(a => !excluded.Contains(a))
            .ToListAsync();

        if (authors.Count == 0)
            return "Unknown";

        return authors[_random.Next(authors.Count)];
    }
}
