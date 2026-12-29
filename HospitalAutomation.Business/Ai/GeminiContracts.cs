using System.Text.Json.Nodes;

namespace HospitalAutomation.Business.Ai;

// Gemini API'nin generateContent uç noktasının kullandığı JSON yapısı.
// Alan adları camelCase olarak yazılır ve okunur.

internal sealed record GeminiRequest(
    GeminiContent SystemInstruction,
    IReadOnlyList<GeminiContent> Contents,
    GeminiGenerationConfig GenerationConfig)
{
    /// <summary>Sağlık verisi içerdiği için isteğin Google tarafında günlüğe kaydedilmemesi istenir.</summary>
    public bool Store => false;
}

internal sealed record GeminiContent(IReadOnlyList<GeminiPart>? Parts, string? Role = null);

internal sealed record GeminiPart(string? Text, bool? Thought = null);

internal sealed record GeminiGenerationConfig(
    int MaxOutputTokens, string? ResponseMimeType, JsonNode? ResponseJsonSchema);

internal sealed record GeminiResponse(
    IReadOnlyList<GeminiCandidate>? Candidates, GeminiPromptFeedback? PromptFeedback);

internal sealed record GeminiCandidate(GeminiContent? Content, string? FinishReason);

internal sealed record GeminiPromptFeedback(string? BlockReason);
