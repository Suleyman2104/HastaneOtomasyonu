using DevExpress.XtraEditors;
using HospitalAutomation.Business.Security;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Modules;

/// <summary>
/// Ana pencerede bir sekme olarak açılan ekranların temel sınıfı. Ana form modülleri yalnızca bu tip üzerinden
/// tanır; yeni bir modül eklemek için ana formu değiştirmek gerekmez.
/// </summary>
public abstract class ModuleControl : XtraUserControl
{
    private readonly List<ModuleActionGroup> _actionGroups = [];
    private ModuleBanner? _banner;

    protected ModuleControl(ServiceRunner services)
    {
        Services = services;
        AutoScaleMode = AutoScaleMode.None;
        Dock = DockStyle.Fill;
        Padding = new Padding(10);
    }

    /// <summary>Komutların açık/kapalı durumu veya ekrandaki bilgi metinleri değişmiş olabilir.</summary>
    public event EventHandler? StateChanged;

    public abstract string Title { get; }

    public abstract ModuleTheme Theme { get; }

    /// <summary>Ekranı açabilmek için gereken yetki. <c>null</c> ise her kullanıcı açabilir.</summary>
    public virtual Permission? RequiredPermission => null;

    public virtual string StatusText => string.Empty;

    public virtual IReadOnlyList<ModuleActionGroup> ActionGroups => _actionGroups;

    protected ServiceRunner Services { get; }

    /// <summary>Renkli başlıkta ekran adının altında görünen bilgi.</summary>
    protected virtual string Description => StatusText;

    /// <summary>Verileri yeniden yükler. Modül her açıldığında çağrılır.</summary>
    public abstract Task RefreshAsync();

    protected override void OnLoad(EventArgs e)
    {
        // En son eklenen denetim en üste yerleşir; başlık, alt sınıfların denetimlerinden sonra eklenmelidir
        _banner = ModuleBanner.ForScreen(Theme, Title);
        _banner.Description = Description;
        Controls.Add(_banner);

        this.ScaleToScreen();
        base.OnLoad(e);
    }

    protected void AddActions(string caption, params ModuleAction[] actions) =>
        _actionGroups.Add(new ModuleActionGroup(caption, actions));

    protected void NotifyStateChanged()
    {
        if (_banner is not null)
        {
            _banner.Description = Description;
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
