using BedrockAI.Services.FeatureFlag;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class FeatureFlagsPage : ContentPage
{
    private readonly IFeatureFlagService _featureFlagService;
    private readonly INotificationService _notificationService;

    public FeatureFlagsPage()
    {
        InitializeComponent();
        _featureFlagService = AppServices.Provider.GetRequiredService<IFeatureFlagService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        FlagsCollection.ItemsSource = await _featureFlagService.GetAllFlagsAsync();
    }

    private async void OnFlagToggled(object sender, ToggledEventArgs e)
    {
        if (sender is Switch toggle && toggle.BindingContext is BedrockAI.Data.Models.FeatureFlag flag)
        {
            await _featureFlagService.SetFlagAsync(flag.Name, e.Value);
            await _notificationService.ShowInfoAsync($"{flag.Name} set to {(e.Value ? "Enabled" : "Disabled")}");
        }
    }
}

