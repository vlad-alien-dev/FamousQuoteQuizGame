using Microsoft.AspNetCore.Mvc;
using Quiz.Api.Application.Admin.Quotes;
using Quiz.Api.Contracts.Quotes;

namespace Quiz.Api.Controllers;

[ApiController]
[Route("api/quotes")]
public sealed class QuotesController : ControllerBase
{
    private readonly IQuoteAdminService _svc;
    public QuotesController(IQuoteAdminService svc) => _svc = svc;

    // TODO: GetList    

    [HttpPost]
    public async Task<ActionResult<QuoteListItemDto>> Create([FromBody] UpsertQuoteDto dto)
        => Ok(await _svc.CreateAsync(dto));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertQuoteDto dto)
    {
        await _svc.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}