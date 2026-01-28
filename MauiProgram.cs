using BedrockAI.Data;
using BedrockAI.Data.Models;
using BedrockAI.Infrastructure.ExternalApis;
using BedrockAI.Services;
using BedrockAI.Services.ApiConfiguration;
using BedrockAI.Services.Auth;
using BedrockAI.Services.Chart;
using BedrockAI.Services.ChatGpt;
using BedrockAI.Services.Document;
using BedrockAI.Services.FeatureFlag;
using BedrockAI.Services.Migrations;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Rag;
using BedrockAI.Services.RoleManagement;
using BedrockAI.Services.Security;
using BedrockAI.Services.Stripe;
using BedrockAI.Services.Subscription;
using BedrockAI.Services.Tenant;
using BedrockAI.Services.UserManagement;
using CommunityToolkit.Maui;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Storage;

namespace BedrockAI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            var databaseConfig = builder.Configuration.GetSection("Database");
            var mysqlConnection = BuildMySqlConnectionString(databaseConfig, builder.Configuration);

            if (!string.IsNullOrEmpty(mysqlConnection))
            {
                var serverVersion = ServerVersion.Parse(
                    databaseConfig["ServerVersion"] ?? "8.0.36-mysql");
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseMySql(mysqlConnection, serverVersion));
            }
            else
            {
                var dbPath = Path.Combine(FileSystem.AppDataDirectory, "bedrockai.db");
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite($"Filename={dbPath}"));
            }

            builder.Services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredLength = 8;
                    options.User.RequireUniqueEmail = true;
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                    options.Lockout.MaxFailedAccessAttempts = 5;
                    options.Lockout.AllowedForNewUsers = true;
                })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient();

            builder.Services.AddSingleton<IDatabaseSyncService, DatabaseSyncService>();
            builder.Services.AddSingleton<IEncryptionService, EncryptionService>();
            builder.Services.AddSingleton<IAuthSessionService, AuthSessionService>();
            builder.Services.AddSingleton<INotificationService, NotificationService>();

            builder.Services.AddScoped<DatabaseSeeder>();
            builder.Services.AddScoped<DatabaseInitializer>();

            builder.Services.AddScoped<IFeatureFlagService, FeatureFlagService>();
            builder.Services.AddScoped<IPermissionService, PermissionService>();
            builder.Services.AddScoped<IIdentityService, IdentityService>();
            builder.Services.AddScoped<IExternalAuthService, ExternalAuthService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<ITenantService, TenantService>();
            builder.Services.AddScoped<IApiConfigurationService, ApiConfigurationService>();
            builder.Services.AddScoped<IChatGptService, ChatGptService>();
            builder.Services.AddScoped<IPromptService, PromptService>();
            builder.Services.AddScoped<IQuestionService, QuestionService>();
            builder.Services.AddScoped<IDocumentService, DocumentService>();
            builder.Services.AddScoped<IChartService, ChartService>();
            builder.Services.AddScoped<IMigrationService, MigrationService>();
            builder.Services.AddScoped<IStripeService, StripeService>();
            builder.Services.AddScoped<IOrganizationSubscriptionService, OrganizationSubscriptionService>();
            builder.Services.AddScoped<ISubscriptionLimitationService, SubscriptionLimitationService>();
            builder.Services.AddScoped<ISubscriptionPlanService, SubscriptionPlanService>();
            builder.Services.AddScoped<IRagService, RagService>();
            builder.Services.AddScoped<IOpenAIFileThreadService, OpenAIFileThreadService>();
            builder.Services.AddScoped<IDocumentProcessor, DocumentProcessor>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
                initializer.InitializeAsync().GetAwaiter().GetResult();
            }

            return app;
        }

        private static string? BuildMySqlConnectionString(IConfigurationSection databaseConfig, IConfiguration configuration)
        {
            if (databaseConfig.Exists() && !string.IsNullOrEmpty(databaseConfig["DatabaseName"]))
            {
                var server = databaseConfig["Server"] ?? "localhost";
                var port = databaseConfig["Port"] ?? "3306";
                var databaseName = databaseConfig["DatabaseName"] ?? "BlazorBedrock";
                var user = databaseConfig["User"] ?? "root";
                var password = databaseConfig["Password"] ?? "";

                if (server.StartsWith("/cloudsql/"))
                {
                    return $"Server={server};Database={databaseName};Uid={user};Pwd={password};";
                }

                return $"Server={server};Database={databaseName};User={user};Password={password};Port={port};AllowUserVariables=True;AllowLoadLocalInfile=True;";
            }

            var fallback = configuration.GetConnectionString("DefaultConnection");
            return string.IsNullOrWhiteSpace(fallback) ? null : fallback;
        }
    }
}
