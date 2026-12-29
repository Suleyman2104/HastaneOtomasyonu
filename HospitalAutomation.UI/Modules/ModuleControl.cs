using DevExpress.XtraEditors;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Modules;

/// <summary>
/// Ana pencerede bir sekme olarak açılan ekranların temel sınıfı. Ana form modülleri yalnızca bu tip üzerinden
/// tanır; yeni bir modül eklemek için ana formu değiştirmek gerekmez.
/// </summary>
public abstract class ModuleControl : XtraUserControl
{
    private readonly List<ModuleActionGroup> _actionGroups = [];

    protected ModuleControl(ServiceRunner services)
    {
        Services = services;
        AutoScaleMode = AutoScaleMode.None;
        Dock = DockStyle.Fill;
        Padding = new Padding(10);
    }

    /// <summary>Komutların açık/kapalı durumu veya durum çubuğu metni değişmiş olabilir.</summary>
    public event EventHandler? StateChanged;

    public abstract string Title { get; }

    public virtual string StatusText => string.Empty;

    public virtual IReadOnlyList<ModuleActionGroup> ActionGroups => _actionGroups;

    protected ServiceRunner Services { get; }

    /// <summary>Verileri yeniden yükler. Modül her açıldığında çağrılır.</summary>
    public abstract Task RefreshAsync();

    protected override void OnLoad(EventArgs e)
    {
        this.ScaleToScreen();
        base.OnLoad(e);
    }

    protected void AddActions(string caption, params ModuleAction[] actions) =>
        _actionGroups.Add(new ModuleActionGroup(caption, actions));

    protected void NotifyStateChanged() => StateChanged?.Invoke(this, EventArgs.Empty);
}
