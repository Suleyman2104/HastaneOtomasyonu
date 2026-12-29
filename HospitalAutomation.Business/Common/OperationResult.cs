using System.Diagnostics.CodeAnalysis;

namespace HospitalAutomation.Business.Common;

/// <summary>
/// Bir servis işleminin sonucu. Servisler hata fırlatmak yerine bu sınıfı döndürür;
/// arayüz yalnızca <see cref="IsSuccess"/> değerine bakıp mesajı gösterir.
/// </summary>
public class OperationResult
{
    protected OperationResult(bool isSuccess, string? errorMessage, string? propertyName)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        PropertyName = propertyName;
    }

    [MemberNotNullWhen(false, nameof(ErrorMessage))]
    public bool IsSuccess { get; }

    /// <summary>Kullanıcıya gösterilebilecek hata mesajı.</summary>
    public string? ErrorMessage { get; }

    /// <summary>Hata tek bir alandan kaynaklanıyorsa o alanın adı.</summary>
    public string? PropertyName { get; }

    public static OperationResult Success() => new(true, null, null);

    public static OperationResult Failure(string errorMessage, string? propertyName = null) =>
        new(false, errorMessage, propertyName);
}

/// <summary>Başarılı olduğunda değer de taşıyan işlem sonucu.</summary>
public sealed class OperationResult<T> : OperationResult
{
    private readonly T? _value;

    private OperationResult(bool isSuccess, T? value, string? errorMessage, string? propertyName)
        : base(isSuccess, errorMessage, propertyName)
    {
        _value = value;
    }

    /// <summary>İşlemin sonucu; yalnızca işlem başarılıysa okunabilir.</summary>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Başarısız bir işlemin sonucu okunamaz.");

    public static OperationResult<T> Success(T value) => new(true, value, null, null);

    public new static OperationResult<T> Failure(string errorMessage, string? propertyName = null) =>
        new(false, default, errorMessage, propertyName);
}
