using BedrockAI.Data.Models;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Subscription;

namespace BedrockAI.Pages;

public partial class SubscriptionPlansPage : ContentPage
{
    private readonly ISubscriptionPlanService _subscriptionPlanService;
    private readonly INotificationService _notificationService;

    public SubscriptionPlansPage()
    {
        InitializeComponent();
        _subscriptionPlanService = AppServices.Provider.GetRequiredService<ISubscriptionPlanService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadPlansAsync();
    }

    private async Task LoadPlansAsync()
    {
        PlanCollection.ItemsSource = await _subscriptionPlanService.GetAllPlansAsync();
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var name = await DisplayPromptAsync("New Plan", "Plan name");
        if (string.IsNullOrWhiteSpace(name)) return;

        var description = await DisplayPromptAsync("New Plan", "Description");
        var monthlyPrice = await DisplayPromptAsync("New Plan", "Monthly price", keyboard: Keyboard.Numeric);
        var yearlyPrice = await DisplayPromptAsync("New Plan", "Yearly price", keyboard: Keyboard.Numeric);
        var currency = await DisplayPromptAsync("New Plan", "Currency (e.g. USD)", initialValue: "USD");
        var stripeProductId = await DisplayPromptAsync("New Plan", "Stripe Product ID (optional)");
        var stripeMonthlyPriceId = await DisplayPromptAsync("New Plan", "Stripe Monthly Price ID (optional)");
        var stripeYearlyPriceId = await DisplayPromptAsync("New Plan", "Stripe Yearly Price ID (optional)");
        var maxUsers = await DisplayPromptAsync("New Plan", "Max users", keyboard: Keyboard.Numeric);
        var maxDocuments = await DisplayPromptAsync("New Plan", "Max documents", keyboard: Keyboard.Numeric);
        var maxCharts = await DisplayPromptAsync("New Plan", "Max charts", keyboard: Keyboard.Numeric);
        var maxConversations = await DisplayPromptAsync("New Plan", "Max conversations", keyboard: Keyboard.Numeric);
        var maxQueriesPerConversation = await DisplayPromptAsync("New Plan", "Max queries per conversation", keyboard: Keyboard.Numeric);
        var maxOrganizations = await DisplayPromptAsync("New Plan", "Max organizations", keyboard: Keyboard.Numeric);
        var canUseAnalysis = await DisplayPromptAsync("New Plan", "Enable ChatGPT analysis? (yes/no)", initialValue: "no");

        _ = decimal.TryParse(monthlyPrice, out var monthly);
        _ = decimal.TryParse(yearlyPrice, out var yearly);
        _ = int.TryParse(maxUsers, out var users);
        _ = int.TryParse(maxDocuments, out var documents);
        _ = int.TryParse(maxCharts, out var charts);
        _ = int.TryParse(maxConversations, out var conversations);
        _ = int.TryParse(maxQueriesPerConversation, out var queries);
        _ = int.TryParse(maxOrganizations, out var organizations);
        var analysisEnabled = string.Equals(canUseAnalysis?.Trim(), "yes", StringComparison.OrdinalIgnoreCase);

        var plan = new SubscriptionPlan
        {
            Name = name,
            Description = description,
            MonthlyPrice = monthly > 0 ? monthly : null,
            YearlyPrice = yearly > 0 ? yearly : null,
            Currency = string.IsNullOrWhiteSpace(currency) ? "USD" : currency.Trim().ToUpperInvariant(),
            StripeProductId = string.IsNullOrWhiteSpace(stripeProductId) ? null : stripeProductId.Trim(),
            StripeMonthlyPriceId = string.IsNullOrWhiteSpace(stripeMonthlyPriceId) ? null : stripeMonthlyPriceId.Trim(),
            StripeYearlyPriceId = string.IsNullOrWhiteSpace(stripeYearlyPriceId) ? null : stripeYearlyPriceId.Trim(),
            MaxUsers = users > 0 ? users : null,
            MaxDocuments = documents > 0 ? documents : null,
            MaxCharts = charts > 0 ? charts : null,
            MaxConversations = conversations > 0 ? conversations : null,
            MaxQueriesPerConversation = queries > 0 ? queries : null,
            MaxOrganizations = organizations > 0 ? organizations : null,
            CanUseChatGptAnalysis = analysisEnabled
        };

        await _subscriptionPlanService.CreatePlanAsync(plan);
        await _notificationService.ShowSuccessAsync("Plan created.");
        await LoadPlansAsync();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not SubscriptionPlan plan)
        {
            return;
        }

        var name = await DisplayPromptAsync("Edit Plan", "Plan name", initialValue: plan.Name);
        if (string.IsNullOrWhiteSpace(name)) return;

        var description = await DisplayPromptAsync("Edit Plan", "Description", initialValue: plan.Description);
        var monthlyPrice = await DisplayPromptAsync("Edit Plan", "Monthly price", initialValue: plan.MonthlyPrice?.ToString());
        var yearlyPrice = await DisplayPromptAsync("Edit Plan", "Yearly price", initialValue: plan.YearlyPrice?.ToString());
        var currency = await DisplayPromptAsync("Edit Plan", "Currency", initialValue: plan.Currency);
        var stripeProductId = await DisplayPromptAsync("Edit Plan", "Stripe Product ID", initialValue: plan.StripeProductId);
        var stripeMonthlyPriceId = await DisplayPromptAsync("Edit Plan", "Stripe Monthly Price ID", initialValue: plan.StripeMonthlyPriceId);
        var stripeYearlyPriceId = await DisplayPromptAsync("Edit Plan", "Stripe Yearly Price ID", initialValue: plan.StripeYearlyPriceId);
        var maxUsers = await DisplayPromptAsync("Edit Plan", "Max users", initialValue: plan.MaxUsers?.ToString());
        var maxDocuments = await DisplayPromptAsync("Edit Plan", "Max documents", initialValue: plan.MaxDocuments?.ToString());
        var maxCharts = await DisplayPromptAsync("Edit Plan", "Max charts", initialValue: plan.MaxCharts?.ToString());
        var maxConversations = await DisplayPromptAsync("Edit Plan", "Max conversations", initialValue: plan.MaxConversations?.ToString());
        var maxQueriesPerConversation = await DisplayPromptAsync("Edit Plan", "Max queries per conversation", initialValue: plan.MaxQueriesPerConversation?.ToString());
        var maxOrganizations = await DisplayPromptAsync("Edit Plan", "Max organizations", initialValue: plan.MaxOrganizations?.ToString());
        var canUseAnalysis = await DisplayPromptAsync("Edit Plan", "Enable ChatGPT analysis? (yes/no)", initialValue: plan.CanUseChatGptAnalysis ? "yes" : "no");

        _ = decimal.TryParse(monthlyPrice, out var monthly);
        _ = decimal.TryParse(yearlyPrice, out var yearly);
        _ = int.TryParse(maxUsers, out var users);
        _ = int.TryParse(maxDocuments, out var documents);
        _ = int.TryParse(maxCharts, out var charts);
        _ = int.TryParse(maxConversations, out var conversations);
        _ = int.TryParse(maxQueriesPerConversation, out var queries);
        _ = int.TryParse(maxOrganizations, out var organizations);
        var analysisEnabled = string.Equals(canUseAnalysis?.Trim(), "yes", StringComparison.OrdinalIgnoreCase);

        plan.Name = name;
        plan.Description = description;
        plan.MonthlyPrice = monthly > 0 ? monthly : null;
        plan.YearlyPrice = yearly > 0 ? yearly : null;
        plan.Currency = string.IsNullOrWhiteSpace(currency) ? "USD" : currency.Trim().ToUpperInvariant();
        plan.StripeProductId = string.IsNullOrWhiteSpace(stripeProductId) ? null : stripeProductId.Trim();
        plan.StripeMonthlyPriceId = string.IsNullOrWhiteSpace(stripeMonthlyPriceId) ? null : stripeMonthlyPriceId.Trim();
        plan.StripeYearlyPriceId = string.IsNullOrWhiteSpace(stripeYearlyPriceId) ? null : stripeYearlyPriceId.Trim();
        plan.MaxUsers = users > 0 ? users : null;
        plan.MaxDocuments = documents > 0 ? documents : null;
        plan.MaxCharts = charts > 0 ? charts : null;
        plan.MaxConversations = conversations > 0 ? conversations : null;
        plan.MaxQueriesPerConversation = queries > 0 ? queries : null;
        plan.MaxOrganizations = organizations > 0 ? organizations : null;
        plan.CanUseChatGptAnalysis = analysisEnabled;

        await _subscriptionPlanService.UpdatePlanAsync(plan);
        await _notificationService.ShowSuccessAsync("Plan updated.");
        await LoadPlansAsync();
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not int planId)
        {
            return;
        }

        var confirm = await DisplayAlert("Delete Plan", "Are you sure?", "Delete", "Cancel");
        if (!confirm) return;

        var deleted = await _subscriptionPlanService.DeletePlanAsync(planId);
        if (!deleted)
        {
            await _notificationService.ShowWarningAsync("Plan could not be deleted. It may be in use.");
            return;
        }

        await _notificationService.ShowSuccessAsync("Plan deleted.");
        await LoadPlansAsync();
    }
}
