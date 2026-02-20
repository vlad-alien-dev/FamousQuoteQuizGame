namespace Quiz.Api.Presentation.DTOs.Users
{
    public sealed class UserListItemDto
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required string Email { get; init; }
        public required bool IsDisabled { get; init; }
        public required DateTime CreatedAtUtc { get; init; }
    }
}
