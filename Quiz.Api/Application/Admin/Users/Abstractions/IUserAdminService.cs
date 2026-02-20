using Quiz.Api.Contracts.Common;
using Quiz.Api.Contracts.Users;
using Quiz.Api.Presentation.DTOs.Users;

namespace Quiz.Api.Application.Admin.Users;

public interface IUserAdminService
{
    Task<PagedResultDto<UserListItemDto>> ListAsync(UserListQuery q);
    Task<UserListItemDto> CreateAsync(UpsertUserDto dto);
    Task UpdateAsync(Guid id, UpsertUserDto dto);
    Task DisableAsync(Guid id, bool disabled);
    Task DeleteAsync(Guid id);
}