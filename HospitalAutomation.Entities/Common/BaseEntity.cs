namespace HospitalAutomation.Entities.Common;

/// <summary>Veritabanında saklanan tüm varlıkların ortak tabanı.</summary>
public abstract class BaseEntity
{
    /// <summary>Birincil anahtar; veritabanı tarafından atanır.</summary>
    public int Id { get; protected set; }

    public DateTime CreatedAt { get; private set; } = DateTime.Now;

    /// <summary>Kayıt pasife alındığında <c>false</c> olur; geçmiş veriler silinmeden korunur.</summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>Listelerde ve mesajlarda gösterilecek ad. Her varlık kendine uygun biçimde tanımlar.</summary>
    public abstract string DisplayName { get; }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    public override string ToString() => DisplayName;
}
