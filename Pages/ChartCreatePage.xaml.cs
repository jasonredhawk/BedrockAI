using BedrockAI.Services.Auth;
using BedrockAI.Services.Chart;
using BedrockAI.Services.Document;
using BedrockAI.Services.Notification;

namespace BedrockAI.Pages;

public partial class ChartCreatePage : ContentPage
{
    private readonly IDocumentService _documentService;
    private readonly IChartService _chartService;
    private readonly IAuthSessionService _authSessionService;
    private readonly INotificationService _notificationService;
    private List<BedrockAI.Data.Models.Document> _documents = new();

    public ChartCreatePage()
    {
        InitializeComponent();
        _documentService = AppServices.Provider.GetRequiredService<IDocumentService>();
        _chartService = AppServices.Provider.GetRequiredService<IChartService>();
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
            return;
        }

        _documents = await _documentService.GetAllDocumentsAsync(
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);
        DocumentPicker.ItemsSource = _documents.Select(d => d.FileName).ToList();
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        if (_authSessionService.CurrentUserId is null || _authSessionService.CurrentTenantId is null)
        {
            await _notificationService.ShowWarningAsync("Select a tenant first.");
            return;
        }

        if (DocumentPicker.SelectedIndex < 0 || DocumentPicker.SelectedIndex >= _documents.Count)
        {
            await _notificationService.ShowWarningAsync("Select a document.");
            return;
        }

        var document = _documents[DocumentPicker.SelectedIndex];
        var sheetData = await _documentService.GetStructuredDataAsync(
            document.Id,
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value,
            maxRows: 5);

        var headers = sheetData.FirstOrDefault()?.Rows.FirstOrDefault();
        if (headers == null || headers.Count < 2)
        {
            await _notificationService.ShowErrorAsync("Document needs at least two columns.");
            return;
        }

        var request = new ChartCreationRequest
        {
            DocumentId = document.Id,
            Configuration = new ChartConfiguration
            {
                Title = ChartTitleEntry.Text?.Trim() ?? "Chart",
                XAxisColumns = new List<string> { headers[0] },
                YAxisColumns = new List<string> { headers[1] },
                ChartType = ChartType.LineMarkers
            }
        };

        var result = await _chartService.CreateChartAsync(
            request,
            _authSessionService.CurrentUserId,
            _authSessionService.CurrentTenantId.Value);

        var outputPath = Path.Combine(FileSystem.AppDataDirectory, result.FileName);
        await File.WriteAllBytesAsync(outputPath, result.ExcelFileBytes);

        StatusLabel.Text = $"Chart saved to: {outputPath}";
        await _notificationService.ShowSuccessAsync("Chart created.");
    }
}

