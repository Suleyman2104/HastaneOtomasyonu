using DevExpress.Utils.Svg;
using HospitalAutomation.Business.Security;

namespace HospitalAutomation.UI.Modules;

/// <summary>Bir modülün şeritte (Ribbon) gösterilen komutu.</summary>
public sealed record ModuleAction(string Caption, SvgImage Icon, Func<Task> ExecuteAsync)
{
    /// <summary>Komutun o an kullanılıp kullanılamayacağı. Verilmezse komut hep açıktır.</summary>
    public Func<bool>? CanExecute { get; init; }

    public Keys Shortcut { get; init; } = Keys.None;

    /// <summary>Komut için gereken yetki. Yetkisi olmayan kullanıcı düğmeyi hiç görmez.</summary>
    public Permission? RequiredPermission { get; init; }

    public bool IsEnabled => CanExecute?.Invoke() ?? true;
}

/// <summary>Şeritte aynı başlık altında duran komutlar.</summary>
public sealed record ModuleActionGroup(string Caption, IReadOnlyList<ModuleAction> Actions);
