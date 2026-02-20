using Microsoft.EntityFrameworkCore;
using Quiz.Api.Common.Exceptions;
using Quiz.Api.Contracts.Users;
using Quiz.Api.Domain.Entities;
using Quiz.Api.Infrastructure.Persistence;
using Quiz.Api.Presentation.DTOs.Users;

namespace Quiz.Api.Application.Admin.Users;

public sealed class UserAdminService : IUserAdminService
{
    private readonly AppDbContext _db;
    public UserAdminService(AppDbContext db) => _db = db;

    public async Task<UserListItemDto> CreateAsync(UpsertUserDto dto)
    {
        var email = dto.Email.Trim();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            throw new ConflictException("Email already exists.");

        var now = DateTime.UtcNow;
        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = dto.Name.Trim(),
            Email = email,
            IsDisabled = false,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return new UserListItemDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            IsDisabled = user.IsDisabled,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }

    public async Task UpdateAsync(Guid id, UpsertUserDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) throw new NotFoundException("User not found.");

        var email = dto.Email.Trim();
        if (await _db.Users.AnyAsync(u => u.Email == email && u.Id != id))
            throw new ConflictException("Email already exists.");

        user.Name = dto.Name.Trim();
        user.Email = email;
        user.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task DisableAsync(Guid id, bool disabled)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) throw new NotFoundException("User not found.");

        user.IsDisabled = disabled;
        user.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user is null) throw new NotFoundException("User not found.");

        _db.Users.Remove(user);
        await _db.SaveChangesAsync();
    }

    private static IQueryable<User> ApplySort(IQueryable<User> q, string? sortBy, string? sortDir)
    {
        var desc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase);

        return (sortBy?.ToLowerInvariant()) switch
        {
            "name" => desc ? q.OrderByDescending(x => x.Name) : q.OrderBy(x => x.Name),
            "email" => desc ? q.OrderByDescending(x => x.Email) : q.OrderBy(x => x.Email),
            "isdisabled" => desc ? q.OrderByDescending(x => x.IsDisabled) : q.OrderBy(x => x.IsDisabled),
            "createdatutc" => desc ? q.OrderByDescending(x => x.CreatedAtUtc) : q.OrderBy(x => x.CreatedAtUtc),
            _ => q.OrderByDescending(x => x.CreatedAtUtc)
        };
    }
}