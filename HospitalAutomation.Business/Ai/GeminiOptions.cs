namespace HospitalAutomation.Business.Ai;

/// <summary>appsettings.json içindeki "Gemini" bölümü.</summary>
public sealed class GeminiOptions
{
    public const string SectionName = "Gemini";

    /// <summary>API anahtarı için kullanılabilecek ortam değişkeni.</summary>
    public const string ApiKeyEnvironmentVariable = "GEMINI_API_KEY";

    /// <summary>appsettings.example.json şablonundaki örnek değer; gerçek bir anahtar sayılmaz.</summary>
    private const string PlaceholderApiKey = "GEMINI_API_ANAHTARINIZ";

    public string ApiKey { get; set; } = string.Empty;

    public string Model { get; set; } = "gemini-3.5-flash-lite";

    public string BaseUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/";

    public bool HasApiKey => !string.IsNullOrWhiteSpace(ApiKey) && ApiKey != PlaceholderApiKey;
}
