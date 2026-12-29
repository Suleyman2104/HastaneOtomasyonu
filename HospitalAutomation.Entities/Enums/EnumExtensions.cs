using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace HospitalAutomation.Entities.Enums;

public static class EnumExtensions
{
    /// <summary>Enum değerinin <see cref="DisplayAttribute"/> ile verilen Türkçe karşılığını döndürür.</summary>
    public static string GetDisplayName(this Enum value)
    {
        string name = value.ToString();
        return value.GetType().GetField(name)?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? name;
    }
}
