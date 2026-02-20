using Microsoft.EntityFrameworkCore;
using Quiz.Api.Contracts.Attempts;
using Quiz.Api.Contracts.Common;
using Quiz.Api.Domain.Entities;
using Quiz.Api.Infrastructure.Persistence;

namespace Quiz.Api.Application.Admin.Attempts;

public sealed class AttemptAdminService : IAttemptAdminService
{
    private readonly AppDbContext _db;
    public AttemptAdminService(AppDbContext db) => _db = db;

    public async Task<PagedResultDto<AttemptListItemDto>> ListAsync(AttemptListQuery q)
    {
        // Note: we project with joins (User + Quote) and stay AsNoTracking for read-only admin list.
        var query = _db.Attempts
            .AsNoTracking()
            .Include(a => a.User)
            .Include(a => a.Quote)
            .AsQueryable();

        // Default: show only answered attempts (this matches "games" / "how he answered them")
        if (!q.IncludeUnanswered)
        {
            query = query.Where(a => a.AnsweredAtUtc != DateTime.MinValue);
        }

        if (q.UserId is not null)
            query = query.Where(a => a.UserId == q.UserId.Value);

        if (q.QuoteId is not null)
            query = query.Where(a => a.QuoteId == q.QuoteId.Value);

        if (q.Mode is not null)
            query = query.Where(a => a.Mode == q.Mode.Value);

        if (q.IsCorrect is not null)
            query = query.Where(a => a.IsCorrect == q.IsCorrect.Value);

        // Date range filter: use AnsweredAtUtc for "history"
        if (q.FromUtc is not null)
            query = query.Where(a => a.AnsweredAtUtc >= q.FromUtc.Value);

        if (q.ToUtc is not null)
            query = query.Where(a => a.AnsweredAtUtc <= q.ToUtc.Value);

        query = ApplySort(query, q.SortBy, q.SortDir);

        var total = await query.CountAsync();
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AttemptListItemDto
            {
                Id = a.Id,

                UserId = a.UserId,
                UserName = a.User.Name,
                UserEmail = a.User.Email,

                QuoteId = a.QuoteId,
                QuoteText = a.Quote.Text,
                CorrectAuthor = a.Quote.AuthorName,

                Mode = a.Mode,
                Answer = a.Answer,
                IsCorrect = a.IsCorrect,

                PresentedAtUtc = a.PresentedAtUtc,
                AnsweredAtUtc = a.AnsweredAtUtc
            })
            .ToListAsync();

        return new PagedResultDto<AttemptListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }

    private static IQueryable<Attempt> ApplySort(IQueryable<Attempt> q, string? sortBy, string? sortDir)
    {
        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        return (sortBy?.ToLowerInvariant()) switch
        {
            "answeredatutc" => desc ? q.OrderByDescending(x => x.AnsweredAtUtc) : q.OrderBy(x => x.AnsweredAtUtc),
            "presentedatutc" => desc ? q.OrderByDescending(x => x.PresentedAtUtc) : q.OrderBy(x => x.PresentedAtUtc),
            "iscorrect" => desc ? q.OrderByDescending(x => x.IsCorrect) : q.OrderBy(x => x.IsCorrect),
            "mode" => desc ? q.OrderByDescending(x => x.Mode) : q.OrderBy(x => x.Mode),
            _ => q.OrderByDescending(x => x.AnsweredAtUtc)
        };
    }
}