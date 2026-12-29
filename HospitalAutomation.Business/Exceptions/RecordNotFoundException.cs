namespace HospitalAutomation.Business.Exceptions;

/// <summary>İşlem yapılmak istenen kayıt bulunamadığında fırlatılır.</summary>
public sealed class RecordNotFoundException : BusinessRuleException
{
    public RecordNotFoundException(string recordName)
        : base($"{recordName} bulunamadı. Kayıt silinmiş olabilir; lütfen listeyi yenileyiniz.")
    {
    }
}
