namespace Quiz.Api.Contracts.Users;

public sealed class UpsertUserDto
{
    public required string Name { get; init; }
    public required string Email { get; init; }
}