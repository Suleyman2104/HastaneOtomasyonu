using System.Text.Json.Nodes;
using HospitalAutomation.Business.Exceptions;

namespace HospitalAutomation.Business.Ai;

/// <summary>
/// Metin üreten bir yapay zekâ modeli. Uygulamanın geri kalanı yalnızca bu arayüzü tanır;
/// farklı bir sağlayıcıya geçmek için yeni bir gerçekleştirim yazmak yeterlidir.
/// </summary>
public interface ITextGenerator
{
    /// <exception cref="AiServiceException">Servise ulaşılamadığında veya yanıt kullanılamadığında.</exception>
    Task<string> GenerateAsync(TextGenerationRequest request, CancellationToken cancellationToken = default);
}

/// <param name="Instruction">Modelin rolü ve uyması gereken kurallar.</param>
/// <param name="Prompt">İşlenecek içerik.</param>
/// <param name="ResponseSchema">Verilirse yanıt, bu JSON şemasına uygun üretilir.</param>
public sealed record TextGenerationRequest(string Instruction, string Prompt, JsonNode? ResponseSchema = null);
