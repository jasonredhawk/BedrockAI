using BedrockAI.Services.Auth;
using BedrockAI.Services.Document;
using BedrockAI.Services.Notification;
using BedrockAI.Services.Rag;

namespace BedrockAI.Pages;

public partial class KnowledgeBasePage : ContentPage
{
    private readonly IRagService _ragService;
    private readonly IDocumentService _documentService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;

    public KnowledgeBasePage()
    {
        InitializeComponent();
        _ragService = AppServices.Provider.GetRequiredService<IRagService>();
        _documentService = AppServices.Provider.GetRequiredService<IDocumentService>();
        _authSessionService = AppServices.Provider.GetRequiredService<IAuthSessionService>();
        _notificationService = AppServices.Provider.GetRequiredService<INotificationService>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadGroupsAsync();
    }

    private async Task LoadGroupsAsync()
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        RagCollection.ItemsSource = await _ragService.GetRagGroupsAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            return;
        }

        var name = await DisplayPromptAsync("New Knowledge Base", "Name");
        if (string.IsNullOrWhiteSpace(name)) return;

        var description = await DisplayPromptAsync("New Knowledge Base", "Description");
        var topKValue = await DisplayPromptAsync("New Knowledge Base", "Top K (default 5)");
        _ = int.TryParse(topKValue, out var topK);
        if (topK <= 0) topK = 5;

        await _ragService.CreateRagGroupAsync(
            name,
            description,
            topK,
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);

        await _notificationService.ShowSuccessAsync("Knowledge base created.");
        await LoadGroupsAsync();
    }

    private async void OnIndexClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is int ragGroupId)
        {
            if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
            {
                return;
            }

            await _ragService.IndexRagGroupAsync(
                ragGroupId,
                _authSessionService.CurrentUserId,
                _authSessionService.CurrentTenantId.Value);

            await _notificationService.ShowInfoAsync("Indexing complete.");
        }
    }

    private async void OnAddDocClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not int ragGroupId)
        {
            return;
        }

        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            return;
        }

        var documents = await _documentService.GetAllDocumentsAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);

        if (!documents.Any())
        {
            await _notificationService.ShowWarningAsync("No documents available.");
            return;
        }

        var selection = await DisplayActionSheet("Select document", "Cancel", null,
            documents.Select(d => d.FileName).ToArray());

        if (string.IsNullOrWhiteSpace(selection) || selection == "Cancel")
        {
            return;
        }

        var document = documents.FirstOrDefault(d => d.FileName == selection);
        if (document == null) return;

        await _ragService.AddDocumentsToRagGroupAsync(
            ragGroupId,
            new List<int> { document.Id },
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);

        await _notificationService.ShowSuccessAsync("Document added to knowledge base.");
        await LoadGroupsAsync();
    }

    private async void OnRemoveDocClicked(object sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not int ragGroupId)
        {
            return;
        }

        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            return;
        }

        var ragGroup = await _ragService.GetRagGroupByIdAsync(
            ragGroupId,
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);

        if (ragGroup == null || !ragGroup.RagGroupDocuments.Any())
        {
            await _notificationService.ShowWarningAsync("No documents in this knowledge base.");
            return;
        }

        var docNames = ragGroup.RagGroupDocuments
            .Select(rgd => rgd.Document.FileName)
            .ToArray();

        var selection = await DisplayActionSheet("Remove document", "Cancel", null, docNames);
        if (string.IsNullOrWhiteSpace(selection) || selection == "Cancel")
        {
            return;
        }

        var doc = ragGroup.RagGroupDocuments.FirstOrDefault(rgd => rgd.Document.FileName == selection);
        if (doc == null) return;

        await _ragService.RemoveDocumentFromRagGroupAsync(
            ragGroupId,
            doc.DocumentId,
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);

        await _notificationService.ShowSuccessAsync("Document removed.");
        await LoadGroupsAsync();
    }

    private async void OnQueryClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is int ragGroupId)
        {
            if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
            {
                return;
            }

            var query = await DisplayPromptAsync("Query Knowledge Base", "Question");
            if (string.IsNullOrWhiteSpace(query)) return;

            var results = await _ragService.QueryRagGroupAsync(
                ragGroupId,
                query,
                _authSessionService.CurrentUserId,
                _authSessionService.CurrentTenantId.Value);

            await DisplayAlert("Results", string.Join("\n\n", results), "OK");
        }
    }
}

