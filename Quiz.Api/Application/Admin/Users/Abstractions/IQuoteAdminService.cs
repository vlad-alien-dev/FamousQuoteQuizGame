using Quiz.Api.Contracts.Quotes;

namespace Quiz.Api.Application.Admin.Quotes;

public interface IQuoteAdminService
{
    // TODO ListAsync();
    Task<QuoteListItemDto> CreateAsync(UpsertQuoteDto dto);
    Task UpdateAsync(int id, UpsertQuoteDto dto);
    Task DeleteAsync(int id);
}