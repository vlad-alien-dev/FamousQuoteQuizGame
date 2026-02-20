using Quiz.Api.Contracts.Common;
using Quiz.Api.Contracts.Quotes;
using Quiz.Api.Presentation.DTOs.Quotes;

namespace Quiz.Api.Application.Admin.Quotes;

public interface IQuoteAdminService
{
    Task<PagedResultDto<QuoteListItemDto>> ListAsync(QuoteListQuery q);
    Task<QuoteListItemDto> CreateAsync(UpsertQuoteDto dto);
    Task UpdateAsync(int id, UpsertQuoteDto dto);
    Task DeleteAsync(int id);
}