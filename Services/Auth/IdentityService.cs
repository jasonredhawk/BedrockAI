using BedrockAI.Data.Models;
using BedrockAI.Services;
using Microsoft.AspNetCore.Identity;

namespace BedrockAI.Services.Auth;

public interface IIdentityService
{
    Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password);
    Task<SignInResult> SignInAsync(string email, string password, bool rememberMe);
    Task SignOutAsync();
    Task<ApplicationUser?> GetUserAsync(string userId);
    Task<SignInResult> ExternalLoginSignInAsync(ExternalLoginData loginData, bool isPersistent);
}

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IDatabaseSyncService _dbSync;
    private readonly IAuthSessionService _authSession;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        IDatabaseSyncService dbSync,
        IAuthSessionService authSession)
    {
        _userManager = userManager;
        _dbSync = dbSync;
        _authSession = authSession;
    }

    public async Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            return await _userManager.CreateAsync(user, password);
        });
    }

    public async Task<SignInResult> SignInAsync(string email, string password, bool rememberMe)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return SignInResult.Failed;
        }

        return await _dbSync.ExecuteAsync(async () =>
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = await _userManager.FindByNameAsync(email);
                if (user == null)
                {
                    // User not found - return failed without revealing this to prevent user enumeration
                    return SignInResult.Failed;
                }
            }

            if (!user.IsActive)
            {
                // User exists but is inactive
                return SignInResult.NotAllowed;
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                return SignInResult.LockedOut;
            }

            var isValid = await _userManager.CheckPasswordAsync(user, password);
            if (!isValid)
            {
                await _userManager.AccessFailedAsync(user);
                if (await _userManager.IsLockedOutAsync(user))
                {
                    return SignInResult.LockedOut;
                }
                return SignInResult.Failed;
            }

            await _userManager.ResetAccessFailedCountAsync(user);
            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            await _authSession.SignInAsync(user, rememberMe);
            return SignInResult.Success;
        });
    }

    public async Task SignOutAsync()
    {
        // SignOutAsync doesn't use DbContext, but wrap it for consistency
        await _dbSync.ExecuteAsync(async () =>
        {
            await _authSession.SignOutAsync();
        });
    }

    public async Task<ApplicationUser?> GetUserAsync(string userId)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            return await _userManager.FindByIdAsync(userId);
        });
    }

    public async Task<SignInResult> ExternalLoginSignInAsync(ExternalLoginData loginData, bool isPersistent)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            var user = await _userManager.FindByLoginAsync(loginData.Provider, loginData.ProviderKey);
            if (user == null && !string.IsNullOrEmpty(loginData.Email))
            {
                user = await _userManager.FindByEmailAsync(loginData.Email);
            }

            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = loginData.Email ?? loginData.ProviderKey,
                    Email = loginData.Email,
                    EmailConfirmed = !string.IsNullOrEmpty(loginData.Email),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                if (!string.IsNullOrEmpty(loginData.Name))
                {
                    var nameParts = loginData.Name.Split(' ', 2);
                    if (nameParts.Length > 0) user.FirstName = nameParts[0];
                    if (nameParts.Length > 1) user.LastName = nameParts[1];
                }

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    return SignInResult.Failed;
                }
            }

            var loginInfo = new UserLoginInfo(loginData.Provider, loginData.ProviderKey, loginData.Provider);
            var addLoginResult = await _userManager.AddLoginAsync(user, loginInfo);
            if (!addLoginResult.Succeeded && addLoginResult.Errors.All(e => e.Code != "LoginAlreadyAssociated"))
            {
                return SignInResult.Failed;
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            await _authSession.SignInAsync(user, isPersistent);
            return SignInResult.Success;
        });
    }
}

public sealed class ExternalLoginData
{
    public string Provider { get; init; } = string.Empty;
    public string ProviderKey { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? Name { get; init; }
}

