using Microsoft.AspNetCore.Mvc;
using Quiz.Api.Application.Admin.Users;
using Quiz.Api.Contracts.Common;
using Quiz.Api.Contracts.Users;
using Quiz.Api.Presentation.DTOs.Users;

namespace Quiz.Api.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserAdminService _svc;
    public UsersController(IUserAdminService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<PagedResultDto<UserListItemDto>>> List([FromQuery] UserListQuery q)
        => Ok(await _svc.ListAsync(q));

    [HttpPost]
    public async Task<ActionResult<UserListItemDto>> Create([FromBody] UpsertUserDto dto)
        => Ok(await _svc.CreateAsync(dto));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpsertUserDto dto)
    {
        await _svc.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpPatch("{id:guid}/disable")]
    public async Task<IActionResult> Disable(Guid id)
    {
        await _svc.DisableAsync(id, true);
        return NoContent();
    }

    [HttpPatch("{id:guid}/enable")]
    public async Task<IActionResult> Enable(Guid id)
    {
        await _svc.DisableAsync(id, false);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _svc.DeleteAsync(id);
        return NoContent();
    }
}