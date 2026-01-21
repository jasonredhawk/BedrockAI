using BedrockAI.Data;
using BedrockAI.Data.Models;
using BedrockAI.Services.ApiConfiguration;
using Microsoft.EntityFrameworkCore;
using Stripe;
using Stripe.Checkout;

namespace BedrockAI.Services.Stripe;

public interface IStripeService
{
    Task<List<StripeSubscription>> GetTenantSubscriptionsAsync(int tenantId);
    Task<StripeSubscription?> GetSubscriptionAsync(int subscriptionId);
    Task<string> CreateCheckoutSessionAsync(int tenantId, string stripePriceId, int subscriptionPlanId, string successUrl, string cancelUrl);
}

public class StripeService : IStripeService
{
    private readonly ApplicationDbContext _context;
    private readonly IApiConfigurationService _apiConfigurationService;

    public StripeService(ApplicationDbContext context, IApiConfigurationService apiConfigurationService)
    {
        _context = context;
        _apiConfigurationService = apiConfigurationService;
    }

    public async Task<List<StripeSubscription>> GetTenantSubscriptionsAsync(int tenantId)
    {
        return await _context.StripeSubscriptions
            .Where(s => s.TenantId == tenantId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<StripeSubscription?> GetSubscriptionAsync(int subscriptionId)
    {
        return await _context.StripeSubscriptions.FindAsync(subscriptionId);
    }

    public async Task<string> CreateCheckoutSessionAsync(int tenantId, string stripePriceId, int subscriptionPlanId, string successUrl, string cancelUrl)
    {
        await ApplyStripeConfigurationAsync();
        var options = new SessionCreateOptions
        {
            PaymentMethodTypes = new List<string> { "card" },
            LineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    Price = stripePriceId,
                    Quantity = 1,
                },
            },
            Mode = "subscription",
            SuccessUrl = successUrl,
            CancelUrl = cancelUrl,
            Metadata = new Dictionary<string, string>
            {
                { "tenantId", tenantId.ToString() },
                { "subscriptionPlanId", subscriptionPlanId.ToString() }
            }
        };

        var service = new SessionService();
        var session = await service.CreateAsync(options);
        return session.Url;
    }

    private async Task ApplyStripeConfigurationAsync()
    {
        var config = await _apiConfigurationService.GetConfigurationAsync("Stripe");
        if (!config.TryGetValue("SecretKey", out var secretKey) || string.IsNullOrWhiteSpace(secretKey))
        {
            throw new InvalidOperationException("Stripe secret key is not configured. Configure it in Admin > Integrations.");
        }

        StripeConfiguration.ApiKey = secretKey;
    }
}

