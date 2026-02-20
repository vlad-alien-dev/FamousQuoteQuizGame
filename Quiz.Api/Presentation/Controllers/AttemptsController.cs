using Microsoft.AspNetCore.Mvc;
using Quiz.Api.Application.Admin.Attempts;
using Quiz.Api.Contracts.Attempts;
using Quiz.Api.Contracts.Common;

namespace Quiz.Api.Controllers;

[ApiController]
[Route("api/attempts")]
public sealed class AttemptsController : ControllerBase
{
    private readonly IAttemptAdminService _svc;
    public AttemptsController(IAttemptAdminService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<AttemptListItemDto>>> List([FromQuery] AttemptListQuery q)
        => Ok(await _svc.ListAsync(q));
}