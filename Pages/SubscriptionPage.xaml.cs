using BedrockAI.Data.Models;
using BedrockAI.Services.Auth;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Stripe;
using BedrockAI.Services.Subscription;
using Microsoft.Maui.ApplicationModel;

namespace BedrockAI.Pages;

public partial class SubscriptionPage : ContentPage
{
    private readonly IOrganizationSubscriptionService _organizationSubscriptionService;
    private readonly ISubscriptionPlanService _subscriptionPlanService;
    private readonly ISubscriptionLimitationService _limitationService;
    private readonly IStripeService _stripeService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;
    private List<SubscriptionPlan> _plans = new();
    private SubscriptionPlan? _currentPlan;

    public SubscriptionPage()
    {
        InitializeComponent();
        _organizationSubscriptionService = AppServices.Provider.GetRequiredService<IOrganizationSubscriptionService>();
        _subscriptionPlanService = AppServices.Provider.GetRequiredService<ISubscriptionPlanService>();
        _limitationService = AppServices.Provider.GetRequiredService<ISubscriptionLimitationService>();
        _stripeService = AppServices.Provider.GetRequiredService<IStripeService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPlansAsync();
        await LoadSubscriptionAsync();
    }

    private async Task LoadPlansAsync()
    {
        _plans = await _subscriptionPlanService.GetAllPlansAsync();
        PlanPicker.ItemsSource = _plans.Select(p => p.Name).ToList();
    }

    private async Task LoadSubscriptionAsync()
    {
        if (_authSessionService.CurrentTenantId is null)
        {
            PlanLabel.Text = "No tenant selected";
            LimitsLabel.Text = "Select a tenant to view subscription details.";
            return;
        }

        _currentPlan = await _organizationSubscriptionService.GetTenantCurrentPlanAsync(_authSessionService.CurrentTenantId.Value);
        if (_currentPlan == null)
        {
            PlanLabel.Text = "None";
            PriceLabel.Text = "No plan assigned.";
        }
        else
        {
            PlanLabel.Text = _currentPlan.Name;
            var monthly = _currentPlan.MonthlyPrice.HasValue ? $"Monthly: {_currentPlan.MonthlyPrice:C}" : "Monthly: n/a";
            var yearly = _currentPlan.YearlyPrice.HasValue ? $"Yearly: {_currentPlan.YearlyPrice:C}" : "Yearly: n/a";
            PriceLabel.Text = $"{monthly} | {yearly}";
        }

        CheckoutMonthlyButton.IsVisible = _currentPlan?.StripeMonthlyPriceId is { Length: > 0 };
        CheckoutYearlyButton.IsVisible = _currentPlan?.StripeYearlyPriceId is { Length: > 0 };

        var limits = await _limitationService.GetTenantLimitationsAsync(_authSessionService.CurrentTenantId);
        if (limits == null)
        {
            LimitsLabel.Text = "No limits configured.";
            return;
        }

        LimitsLabel.Text = string.Join(Environment.NewLine, new[]
        {
            $"Users: {FormatLimit(limits.MaxUsers)}",
            $"Documents: {FormatLimit(limits.MaxDocuments)}",
            $"Charts: {FormatLimit(limits.MaxCharts)}",
            $"Conversations: {FormatLimit(limits.MaxConversations)}",
            $"Queries per conversation: {FormatLimit(limits.MaxQueriesPerConversation)}",
            $"ChatGPT analysis: {(limits.CanUseChatGptAnalysis ? "Enabled" : "Disabled")}"
        });
    }

    private static string FormatLimit(int? value)
    {
        return value.HasValue ? value.Value.ToString() : "Unlimited";
    }

    private async void OnAssignClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentTenantId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        if (PlanPicker.SelectedIndex < 0 || PlanPicker.SelectedIndex >= _plans.Count)
        {
            await _notificationService.ShowWarningAsync("Select a plan.");
            return;
        }

        var plan = _plans[PlanPicker.SelectedIndex];
        await _organizationSubscriptionService.AssignSubscriptionAsync(_authSessionService.CurrentTenantId.Value, plan.Id);
        await _notificationService.ShowSuccessAsync("Subscription updated.");
        await LoadSubscriptionAsync();
    }

    private async void OnCheckoutMonthlyClicked(object sender, EventArgs e)
    {
        await StartCheckoutAsync(priceIdSelector: plan => plan.StripeMonthlyPriceId);
    }

    private async void OnCheckoutYearlyClicked(object sender, EventArgs e)
    {
        await StartCheckoutAsync(priceIdSelector: plan => plan.StripeYearlyPriceId);
    }

    private async Task StartCheckoutAsync(Func<SubscriptionPlan, string?> priceIdSelector)
    {
        if (_authSessionService.CurrentTenantId is null || _currentPlan == null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant and plan first.");
            return;
        }

        var priceId = priceIdSelector(_currentPlan);
        if (string.IsNullOrWhiteSpace(priceId))
        {
            await _notificationService.ShowWarningAsync("Stripe price ID is not configured for this plan.");
            return;
        }

        var successUrl = "https://example.com/success";
        var cancelUrl = "https://example.com/cancel";

        try
        {
            var checkoutUrl = await _stripeService.CreateCheckoutSessionAsync(
                _authSessionService.CurrentTenantId.Value,
                priceId,
                _currentPlan.Id,
                successUrl,
                cancelUrl);

            await Launcher.Default.OpenAsync(new Uri(checkoutUrl));
        }
        catch (Exception ex)
        {
            await _notificationService.ShowErrorAsync($"Checkout failed: {ex.Message}");
        }
    }
}
