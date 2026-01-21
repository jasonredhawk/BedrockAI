namespace BedrockAI;

public static class AppServices
{
    public static IServiceProvider Provider =>
        Application.Current?.Handler?.MauiContext?.Services
        ?? throw new InvalidOperationException("Service provider is not available.");
}
