using BedrockAI.Data.Configurations;
using BedrockAI.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BedrockAI.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<UserTenant> UserTenants => Set<UserTenant>();
    public new DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<MigrationEntry> MigrationEntries => Set<MigrationEntry>();
    public DbSet<ChatGptPrompt> ChatGptPrompts => Set<ChatGptPrompt>();
    public DbSet<ChatGptApiKey> ChatGptApiKeys => Set<ChatGptApiKey>();
    public DbSet<ChatGptConversation> ChatGptConversations => Set<ChatGptConversation>();
    public DbSet<ChatGptMessage> ChatGptMessages => Set<ChatGptMessage>();
    public DbSet<StripeSubscription> StripeSubscriptions => Set<StripeSubscription>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<SavedChart> SavedCharts => Set<SavedChart>();
    public DbSet<SubscriptionPlan> SubscriptionPlans => Set<SubscriptionPlan>();
    public DbSet<TenantSubscription> TenantSubscriptions => Set<TenantSubscription>();
    public DbSet<ChatGptQuestionGroup> ChatGptQuestionGroups => Set<ChatGptQuestionGroup>();
    public DbSet<ChatGptQuestion> ChatGptQuestions => Set<ChatGptQuestion>();
    public DbSet<ChatGptQuestionResponse> ChatGptQuestionResponses => Set<ChatGptQuestionResponse>();
    public DbSet<ApiConfiguration> ApiConfigurations => Set<ApiConfiguration>();
    public DbSet<RagGroup> RagGroups => Set<RagGroup>();
    public DbSet<RagGroupDocument> RagGroupDocuments => Set<RagGroupDocument>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new ApplicationUserConfiguration());
        builder.ApplyConfiguration(new TenantConfiguration());
        builder.ApplyConfiguration(new UserTenantConfiguration());
        builder.ApplyConfiguration(new ApplicationRoleConfiguration());
        builder.ApplyConfiguration(new UserRoleConfiguration());
        builder.ApplyConfiguration(new PermissionConfiguration());
        builder.ApplyConfiguration(new RolePermissionConfiguration());
        builder.ApplyConfiguration(new FeatureFlagConfiguration());
        builder.ApplyConfiguration(new MigrationEntryConfiguration());
        builder.ApplyConfiguration(new ChatGptPromptConfiguration());
        builder.ApplyConfiguration(new ChatGptApiKeyConfiguration());
        builder.ApplyConfiguration(new ChatGptConversationConfiguration());
        builder.ApplyConfiguration(new ChatGptMessageConfiguration());
        builder.ApplyConfiguration(new StripeSubscriptionConfiguration());
        builder.ApplyConfiguration(new UserProfileConfiguration());
        builder.ApplyConfiguration(new DocumentConfiguration());
        builder.ApplyConfiguration(new SavedChartConfiguration());
        builder.ApplyConfiguration(new SubscriptionPlanConfiguration());
        builder.ApplyConfiguration(new TenantSubscriptionConfiguration());
        builder.ApplyConfiguration(new ChatGptQuestionGroupConfiguration());
        builder.ApplyConfiguration(new ChatGptQuestionConfiguration());
        builder.ApplyConfiguration(new ChatGptQuestionResponseConfiguration());
        builder.ApplyConfiguration(new ApiConfigurationConfiguration());
        builder.ApplyConfiguration(new RagGroupConfiguration());
        builder.ApplyConfiguration(new RagGroupDocumentConfiguration());

        builder.Entity<ApplicationUser>().ToTable("Users");
        builder.Entity<ApplicationRole>().ToTable("Roles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoleClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");
    }
}
