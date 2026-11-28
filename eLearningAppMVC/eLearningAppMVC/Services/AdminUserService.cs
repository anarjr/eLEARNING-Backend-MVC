using eLearningAppMVC.Helpers;
using eLearningAppMVC.Helpers.Enums;
using eLearningAppMVC.Helpers.Extensions;
using eLearningAppMVC.Models;
using eLearningAppMVC.ViewModels.Admin.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using eLearningAppMVC.Services.Interfaces;

namespace eLearningAppMVC.Services;

/// <summary>Implements administrative user lookup and deletion.</summary>
public sealed class AdminUserService : IAdminUserService
{
    private static readonly string AdminRole = Roles.Admin.ToString();
    private readonly UserManager<AppUser> _userManager;

    /// <summary>Initializes the administrative user service.</summary>
    /// <param name="userManager">The ASP.NET Core Identity user manager.</param>
    public AdminUserService(UserManager<AppUser> userManager) => _userManager = userManager;

    /// <inheritdoc />
    public Task<PagedResult<UserVM>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        return _userManager.Users.AsNoTracking()
            .OrderBy(user => user.Email)
            .ThenBy(user => user.Id)
            .Select(user => new UserVM
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                EmailConfirmed = user.EmailConfirmed,
                IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
            })
            .ToPagedResultAsync(pageNumber, pageSize, cancellationToken);
    }

    public Task<List<UserVM>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return _userManager.Users.AsNoTracking()
            .OrderBy(user => user.Email)
            .ThenBy(user => user.Id)
            .Select(user => new UserVM
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                EmailConfirmed = user.EmailConfirmed,
                IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow
            })
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<UserDetailVM?> GetDetailsAsync(string id, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);
        return new UserDetailVM
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            EmailConfirmed = user.EmailConfirmed,
            IsLockedOut = user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow,
            Roles = roles.OrderBy(role => role, StringComparer.Ordinal).ToArray()
        };
    }

    /// <inheritdoc />
    public async Task<AdminUserDeleteResult> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await _userManager.FindByIdAsync(id);
        if (user is null)
        {
            return AdminUserDeleteResult.NotFound;
        }

        if (await _userManager.IsInRoleAsync(user, AdminRole))
        {
            var administrators = await _userManager.GetUsersInRoleAsync(AdminRole);
            if (administrators.Count <= 1)
            {
                return AdminUserDeleteResult.LastAdministrator;
            }
        }

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to delete user '{id}': {errors}");
        }

        return AdminUserDeleteResult.Deleted;
    }

    public async Task DeleteCheckedAsync(string id, CancellationToken cancellationToken = default)
    {
        var result = await DeleteAsync(id, cancellationToken);
        if (result == AdminUserDeleteResult.NotFound)
        {
            throw new Exception("User not found.");
        }

        if (result == AdminUserDeleteResult.LastAdministrator)
        {
            throw new Exception("The last administrator cannot be deleted.");
        }
    }
}
