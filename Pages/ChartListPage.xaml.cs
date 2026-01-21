using BedrockAI.Services.Auth;
using BedrockAI.Services.Chart;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class ChartListPage : ContentPage
{
    private readonly IChartService _chartService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public ChartListPage()
    {
        InitializeComponent();
        _chartService = AppServices.Provider.GetRequiredService<IChartService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadChartsAsync();
    }

    private async Task LoadChartsAsync()
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            return;
        }

        ChartCollection.ItemsSource = await _chartService.GetSavedChartsAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            return;
        }

        if (sender is Button button && button.CommandParameter is int chartId)
        {
            var deleted = await _chartService.DeleteSavedChartAsync(
                chartId,
                _authSessionService.CurrentUserId,
                _authSessionService.CurrentTenantId.Value);

            if (deleted)
            {
                await _notificationService.ShowSuccessAsync("Chart deleted.");
                await LoadChartsAsync();
            }
        }
    }
}

