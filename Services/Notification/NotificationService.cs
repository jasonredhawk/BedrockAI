using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui.Dispatching;

namespace BedrockAI.Services.Notification;

public interface INotificationService
{
    Task ShowSuccessAsync(string message);
    Task ShowErrorAsync(string message);
    Task ShowWarningAsync(string message);
    Task ShowInfoAsync(string message);
}

public class NotificationService : INotificationService
{
    private const ToastDuration DefaultToastDuration = ToastDuration.Short;

    public async Task ShowSuccessAsync(string message)
    {
        await ShowToastAsync("Success", message);
    }

    public async Task ShowErrorAsync(string message)
    {
        await ShowToastAsync("Error", message);
    }

    public async Task ShowWarningAsync(string message)
    {
        await ShowToastAsync("Warning", message);
    }

    public async Task ShowInfoAsync(string message)
    {
        await ShowToastAsync("Info", message);
    }

    private static async Task ShowToastAsync(string title, string message)
    {
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            if (Application.Current?.MainPage != null)
            {
                var toast = Toast.Make($"{title}: {message}", DefaultToastDuration);
                await toast.Show();
            }
        });
    }
}
