using BedrockAI.Services.Auth;
using BedrockAI.Services.Document;
using BedrockAI.Services.Notification;
using Microsoft.Maui.Storage;

namespace BedrockAI.Pages;

public partial class DocumentUploadPage : ContentPage
{
    private readonly IDocumentService _documentService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public DocumentUploadPage()
    {
        InitializeComponent();
        _documentService = AppServices.Provider.GetRequiredService<IDocumentService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    private async void OnPickFileClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        var result = await FilePicker.Default.PickAsync();
        if (result == null) return;

        await using var stream = await result.OpenReadAsync();
        var document = await _documentService.UploadDocumentAsync(
            stream,
            result.FileName,
            result.ContentType ?? "application/octet-stream",
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value,
            TitleEntry.Text?.Trim(),
            AuthorEntry.Text?.Trim());

        StatusLabel.Text = $"Uploaded: {document.FileName}";
        await _notificationService.ShowSuccessAsync("Document uploaded.");
    }
}

