using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui.Dispatching;
using System.Runtime.InteropServices;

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
            var page = GetActivePage();
            if (page == null) return;

            try
            {
                var toast = Toast.Make($"{title}: {message}", DefaultToastDuration);
                await toast.Show();
            }
            catch (COMException)
            {
                // Windows notifications can fail in unpackaged apps; fall back to alert.
                await page.DisplayAlert(title, message, "OK");
            }
            catch
            {
                await page.DisplayAlert(title, message, "OK");
            }
        });
    }

    private static Page? GetActivePage()
    {
        var app = Application.Current;
        if (app == null)
        {
            return null;
        }

        if (app.Windows.Count > 0)
        {
            return app.Windows[0].Page;
        }

        return app.MainPage;
    }
}
