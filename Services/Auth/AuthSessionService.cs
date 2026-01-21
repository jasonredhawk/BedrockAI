using BedrockAI.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Maui.Storage;

namespace BedrockAI.Services.Auth;

public interface IAuthSessionService
{
    string? CurrentUserId { get; }
    int? CurrentTenantId { get; }
    Task SignInAsync(ApplicationUser user, bool rememberMe);
    Task SignOutAsync();
    Task<ApplicationUser?> GetCurrentUserAsync();
    Task SetCurrentTenantIdAsync(int? tenantId);
}

public class AuthSessionService : IAuthSessionService
{
    private const string UserIdKey = "Auth.CurrentUserId";
    private const string TenantIdKey = "Auth.CurrentTenantId";

    private readonly UserManager<ApplicationUser> _userManager;

    public AuthSessionService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public string? CurrentUserId => Preferences.Default.Get(UserIdKey, string.Empty) is { Length: > 0 } id ? id : null;

    public int? CurrentTenantId => Preferences.Default.Get(TenantIdKey, -1) is var value && value > 0 ? value : null;

    public Task SignInAsync(ApplicationUser user, bool rememberMe)
    {
        Preferences.Default.Set(UserIdKey, user.Id);
        if (user.LastSelectedTenantId.HasValue)
        {
            Preferences.Default.Set(TenantIdKey, user.LastSelectedTenantId.Value);
        }
        return Task.CompletedTask;
    }

    public Task SignOutAsync()
    {
        Preferences.Default.Remove(UserIdKey);
        Preferences.Default.Remove(TenantIdKey);
        return Task.CompletedTask;
    }

    public async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        if (CurrentUserId is null)
        {
            return null;
        }

        return await _userManager.FindByIdAsync(CurrentUserId);
    }

    public Task SetCurrentTenantIdAsync(int? tenantId)
    {
        if (tenantId.HasValue)
        {
            Preferences.Default.Set(TenantIdKey, tenantId.Value);
        }
        else
        {
            Preferences.Default.Remove(TenantIdKey);
        }

        return Task.CompletedTask;
    }
}
