using Microsoft.EntityFrameworkCore;
using Quiz.Api.Common.Exceptions;
using Quiz.Api.Contracts.Common;
using Quiz.Api.Contracts.Quotes;
using Quiz.Api.Domain.Entities;
using Quiz.Api.Infrastructure.Persistence;
using Quiz.Api.Presentation.DTOs.Quotes;

namespace Quiz.Api.Application.Admin.Quotes;

public sealed class QuoteAdminService : IQuoteAdminService
{
    private readonly AppDbContext _db;
    public QuoteAdminService(AppDbContext db) => _db = db;

    public async Task<PagedResultDto<QuoteListItemDto>> ListAsync(QuoteListQuery q)
    {
        var query = _db.Quotes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Author))
        {
            var a = q.Author.Trim();
            query = query.Where(x => x.AuthorName.Contains(a));
        }

        if (!string.IsNullOrWhiteSpace(q.Text))
        {
            var t = q.Text.Trim();
            query = query.Where(x => x.Text.Contains(t));
        }

        query = ApplySort(query, q.SortBy, q.SortDir);

        var total = await query.CountAsync();
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, 100);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new QuoteListItemDto
            {
                Id = x.Id,
                Text = x.Text,
                AuthorName = x.AuthorName,
                CreatedAtUtc = x.CreatedAtUtc
            })
            .ToListAsync();

        return new PagedResultDto<QuoteListItemDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            Total = total
        };
    }


    public async Task<QuoteListItemDto> CreateAsync(UpsertQuoteDto dto)
    {
        var now = DateTime.UtcNow;

        var quote = new Quote
        {
            Text = dto.Text.Trim(),
            AuthorName = dto.AuthorName.Trim(),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _db.Quotes.Add(quote);
        await _db.SaveChangesAsync();

        return new QuoteListItemDto
        {
            Id = quote.Id,
            Text = quote.Text,
            AuthorName = quote.AuthorName,
            CreatedAtUtc = quote.CreatedAtUtc
        };
    }

    public async Task UpdateAsync(int id, UpsertQuoteDto dto)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(x => x.Id == id);
        if (quote is null) throw new NotFoundException("Quote not found.");

        quote.Text = dto.Text.Trim();
        quote.AuthorName = dto.AuthorName.Trim();
        quote.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var quote = await _db.Quotes.FirstOrDefaultAsync(x => x.Id == id);
        if (quote is null) throw new NotFoundException("Quote not found.");

        _db.Quotes.Remove(quote);
        await _db.SaveChangesAsync();
    }

    private static IQueryable<Quote> ApplySort(IQueryable<Quote> q, string? sortBy, string? sortDir)
    {
        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        return (sortBy?.ToLowerInvariant()) switch
        {
            "authorname" => desc ? q.OrderByDescending(x => x.AuthorName) : q.OrderBy(x => x.AuthorName),
            "createdatutc" => desc ? q.OrderByDescending(x => x.CreatedAtUtc) : q.OrderBy(x => x.CreatedAtUtc),
            _ => desc ? q.OrderByDescending(x => x.CreatedAtUtc) : q.OrderByDescending(x => x.CreatedAtUtc)
        };
    }
}