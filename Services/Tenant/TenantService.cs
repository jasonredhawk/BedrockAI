using BedrockAI.Data;
using BedrockAI.Data.Models;
using BedrockAI.Services;
using BedrockAI.Services.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TenantModel = BedrockAI.Data.Models.Tenant;

namespace BedrockAI.Services.Tenant;

public interface ITenantService
{
    Task<TenantModel?> GetCurrentTenantAsync();
    Task<List<TenantModel>> GetUserTenantsAsync(string userId);
    Task<bool> SetCurrentTenantAsync(int tenantId);
    Task<bool> UserHasAccessToTenantAsync(string userId, int tenantId);
    Task<TenantModel?> CreateTenantAsync(string name, string? description, string? domain, string userId);
    int? GetCurrentTenantId();
    Task<int?> GetLastSelectedTenantIdAsync(string userId);
}

public class TenantService : ITenantService
{
    private readonly ApplicationDbContext _context;
    private readonly IDatabaseSyncService _dbSync;
    private readonly IAuthSessionService _authSession;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public TenantService(
        ApplicationDbContext context,
        IDatabaseSyncService dbSync,
        IAuthSessionService authSession,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager)
    {
        _context = context;
        _dbSync = dbSync;
        _authSession = authSession;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<TenantModel?> GetCurrentTenantAsync()
    {
        var tenantId = GetCurrentTenantId();
        if (tenantId == null) return null;

        return await _dbSync.ExecuteAsync(async () =>
        {
            return await _context.Tenants
                .FirstOrDefaultAsync(t => t.Id == tenantId);
        });
    }

    public async Task<List<TenantModel>> GetUserTenantsAsync(string userId)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            return await _context.UserTenants
                .Where(ut => ut.UserId == userId && ut.IsActive)
                .Include(ut => ut.Tenant)
                .Select(ut => ut.Tenant)
                .Where(t => t.IsActive)
                .ToListAsync();
        });
    }

    public async Task<bool> SetCurrentTenantAsync(int tenantId)
    {
        var userId = _authSession.CurrentUserId;
        if (string.IsNullOrEmpty(userId)) return false;

        // Verify user has access to this tenant
        var hasAccess = await UserHasAccessToTenantAsync(userId, tenantId);
        if (!hasAccess) return false;

        // Save to database as user's last selected tenant
        await _dbSync.ExecuteAsync(async () =>
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.LastSelectedTenantId = tenantId;
                await _userManager.UpdateAsync(user);
            }
        });

        await _authSession.SetCurrentTenantIdAsync(tenantId);

        return true;
    }

    public async Task<bool> UserHasAccessToTenantAsync(string userId, int tenantId)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            return await _context.UserTenants
                .AnyAsync(ut => ut.UserId == userId && ut.TenantId == tenantId && ut.IsActive);
        });
    }

    public async Task<TenantModel?> CreateTenantAsync(string name, string? description, string? domain, string userId)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            var tenant = new TenantModel
            {
                Name = name,
                Description = description,
                Domain = domain,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync();

            // Link user to the new tenant
            var userTenant = new UserTenant
            {
                UserId = userId,
                TenantId = tenant.Id,
                IsActive = true
            };

            _context.UserTenants.Add(userTenant);
            await _context.SaveChangesAsync();

            // Assign Admin role to the creator for this tenant
            var adminRole = await _roleManager.FindByNameAsync("Admin");
            if (adminRole != null)
            {
                var userRoleExists = await _context.UserRoles
                    .AnyAsync(ur => ur.UserId == userId && ur.RoleId == adminRole.Id && ur.TenantId == tenant.Id);
                
                if (!userRoleExists)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        UserId = userId,
                        RoleId = adminRole.Id,
                        TenantId = tenant.Id
                    });
                    await _context.SaveChangesAsync();
                }
            }

            // Set as current tenant (note: this will use the semaphore again, but that's ok)
            await SetCurrentTenantAsync(tenant.Id);

            return tenant;
        });
    }

    public int? GetCurrentTenantId()
    {
        return _authSession.CurrentTenantId;
    }

    public async Task<int?> GetLastSelectedTenantIdAsync(string userId)
    {
        return await _dbSync.ExecuteAsync(async () =>
        {
            var user = await _userManager.FindByIdAsync(userId);
            return user?.LastSelectedTenantId;
        });
    }
}

