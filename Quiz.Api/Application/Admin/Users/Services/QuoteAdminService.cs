using Microsoft.EntityFrameworkCore;
using Quiz.Api.Common.Exceptions;
using Quiz.Api.Contracts.Quotes;
using Quiz.Api.Domain.Entities;
using Quiz.Api.Infrastructure.Persistence;

namespace Quiz.Api.Application.Admin.Quotes;

public sealed class QuoteAdminService : IQuoteAdminService
{
    private readonly AppDbContext _db;
    public QuoteAdminService(AppDbContext db) => _db = db;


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