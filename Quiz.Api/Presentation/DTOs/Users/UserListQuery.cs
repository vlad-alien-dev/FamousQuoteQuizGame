using Quiz.Api.Contracts.Common;

namespace Quiz.Api.Presentation.DTOs.Users;

public sealed class UserListQuery : ListQuery
{
    public string? Search { get; init; }
    public bool? IsDisabled { get; init; }
}