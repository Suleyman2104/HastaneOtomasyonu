using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HospitalAutomation.Business.Exceptions;

namespace HospitalAutomation.Business.Ai;

/// <summary>Google Gemini API'sini HttpClient ile çağırır.</summary>
internal sealed class GeminiTextGenerator : ITextGenerator
{
    public const string ApiKeyHeader = "x-goog-api-key";

    private const int MaxAttempts = 3;

    // Modelin yanıttan önceki düşünme adımları da bu sınıra dahildir.
    private const int MaxOutputTokens = 4096;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly GeminiOptions _options;

    public GeminiTextGenerator(HttpClient httpClient, GeminiOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<string> GenerateAsync(
        TextGenerationRequest request, CancellationToken cancellationToken = default)
    {
        if (!_options.HasApiKey)
        {
            throw new AiServiceException(
                "Gemini API anahtarı tanımlı değil. appsettings.json dosyasındaki \"Gemini:ApiKey\" alanına " +
                $"anahtarınızı yazınız veya {GeminiOptions.ApiKeyEnvironmentVariable} ortam değişkenini tanımlayınız.");
        }

        try
        {
            using HttpResponseMessage response = await SendWithRetryAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                throw await CreateErrorAsync(response, cancellationToken);
            }

            GeminiResponse? body = await response.Content.ReadFromJsonAsync<GeminiResponse>(
                JsonOptions, cancellationToken);
            return ExtractText(body);
        }
        catch (HttpRequestException exception)
        {
            throw new AiServiceException(
                "Yapay zekâ servisine ulaşılamadı. İnternet bağlantınızı kontrol ediniz.", exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AiServiceException(
                "Yapay zekâ servisi zamanında yanıt vermedi. Lütfen tekrar deneyiniz.", exception);
        }
        catch (JsonException exception)
        {
            throw new AiServiceException("Yapay zekâ servisinin yanıtı okunamadı.", exception);
        }
    }

    /// <summary>Sunucu geçici olarak yoğunsa kısa aralıklarla yeniden dener.</summary>
    private async Task<HttpResponseMessage> SendWithRetryAsync(
        TextGenerationRequest request, CancellationToken cancellationToken)
    {
        for (int attempt = 1; ; attempt++)
        {
            // Gönderilmiş bir istek nesnesi yeniden kullanılamadığı için her denemede yenisi oluşturulur.
            using HttpRequestMessage message = CreateMessage(request);
            HttpResponseMessage response = await _httpClient.SendAsync(message, cancellationToken);

            bool isTemporaryFailure = (int)response.StatusCode >= 500;
            if (!isTemporaryFailure || attempt == MaxAttempts)
            {
                return response;
            }

            response.Dispose();
            await Task.Delay(TimeSpan.FromSeconds(attempt), cancellationToken);
        }
    }

    private HttpRequestMessage CreateMessage(TextGenerationRequest request)
    {
        var body = new GeminiRequest(
            new GeminiContent([new GeminiPart(request.Instruction)]),
            [new GeminiContent([new GeminiPart(request.Prompt)], Role: "user")],
            new GeminiGenerationConfig(
                MaxOutputTokens,
                request.ResponseSchema is null ? null : "application/json",
                request.ResponseSchema));

        var message = new HttpRequestMessage(
            HttpMethod.Post, $"models/{Uri.EscapeDataString(_options.Model)}:generateContent")
        {
            Content = JsonContent.Create(body, options: JsonOptions)
        };
        message.Headers.Add(ApiKeyHeader, _options.ApiKey.Trim());
        return message;
    }

    private static string ExtractText(GeminiResponse? response)
    {
        if (response?.PromptFeedback?.BlockReason is not null)
        {
            throw new AiServiceException("Metin, yapay zekâ servisinin güvenlik filtresi tarafından reddedildi.");
        }

        GeminiCandidate? candidate = response?.Candidates?.FirstOrDefault();
        switch (candidate?.FinishReason)
        {
            case null or "STOP":
                break;
            case "MAX_TOKENS":
                throw new AiServiceException("Yapay zekâ yanıtı yarıda kesildi. Lütfen tekrar deneyiniz.");
            default:
                throw new AiServiceException("Yapay zekâ servisi bu metin için yanıt üretmedi.");
        }

        // Modelin düşünme adımları yanıta dahil edilmez.
        string text = string.Concat(
            candidate?.Content?.Parts?.Where(part => part.Thought != true).Select(part => part.Text) ?? []);

        return string.IsNullOrWhiteSpace(text)
            ? throw new AiServiceException("Yapay zekâ servisi boş yanıt döndürdü. Lütfen tekrar deneyiniz.")
            : text.Trim();
    }

    private async Task<AiServiceException> CreateErrorAsync(
        HttpResponseMessage response, CancellationToken cancellationToken)
    {
        string details = await response.Content.ReadAsStringAsync(cancellationToken);

        // Geçersiz anahtar 401 yerine 400 koduyla ve bu nedenle bildirilir.
        bool isKeyRejected = details.Contains("API_KEY_INVALID", StringComparison.Ordinal);

        string message = response.StatusCode switch
        {
            _ when isKeyRejected => InvalidKeyMessage,
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden => InvalidKeyMessage,
            HttpStatusCode.NotFound =>
                $"\"{_options.Model}\" modeli bulunamadı. appsettings.json dosyasındaki \"Gemini:Model\" değerini kontrol ediniz.",
            HttpStatusCode.TooManyRequests =>
                "Yapay zekâ kullanım kotası doldu. Lütfen bir süre sonra tekrar deneyiniz.",
            >= HttpStatusCode.InternalServerError =>
                "Yapay zekâ servisi şu anda yoğun. Lütfen birazdan tekrar deneyiniz.",
            _ => $"Yapay zekâ servisi isteği kabul etmedi (HTTP {(int)response.StatusCode})."
        };

        return new AiServiceException(message, new HttpRequestException(details, null, response.StatusCode));
    }

    private const string InvalidKeyMessage =
        "Gemini API anahtarı geçersiz veya bu işlem için yetkisi yok. appsettings.json dosyasındaki anahtarı kontrol ediniz.";
}
