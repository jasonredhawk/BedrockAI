using BedrockAI.Services.Auth;
using BedrockAI.Services.Document;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class DocumentLibraryPage : ContentPage
{
    private readonly IDocumentService _documentService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public DocumentLibraryPage()
    {
        InitializeComponent();
        _documentService = AppServices.Provider.GetRequiredService<IDocumentService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadDocumentsAsync();
    }

    private async Task LoadDocumentsAsync()
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        var docs = await _documentService.GetAllDocumentsAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);
        DocumentCollection.ItemsSource = docs;
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            return;
        }

        if (sender is Button button && button.CommandParameter is int documentId)
        {
            var deleted = await _documentService.DeleteDocumentAsync(
                documentId,
                _authSessionService.CurrentUserId,
                _authSessionService.CurrentTenantId.Value);

            if (deleted)
            {
                await _notificationService.ShowSuccessAsync("Document deleted.");
                await LoadDocumentsAsync();
            }
        }
    }
}

