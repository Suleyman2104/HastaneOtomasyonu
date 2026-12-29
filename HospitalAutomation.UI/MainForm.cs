using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Modules;

namespace HospitalAutomation.UI;

/// <summary>
/// Uygulamanın ana penceresi. Her modül şeritte bir sekmedir; sekme seçilince modülün ekranı açılır ve
/// yalnızca o modülün komutları görünür.
/// </summary>
public sealed class MainForm : RibbonForm
{
    private readonly PanelControl _content = new() { Dock = DockStyle.Fill };
    private readonly BarStaticItem _status = new();
    private readonly Dictionary<RibbonPage, ModuleControl> _modules = [];
    private readonly List<(BarButtonItem Button, ModuleAction Action)> _buttons = [];
    private bool _isExecuting;

    public MainForm(IEnumerable<ModuleControl> modules)
    {
        Text = Messages.ApplicationName;
        IconOptions.SvgImage = Icons.Hospital;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 760);
        MinimumSize = new Size(1000, 640);
        WindowState = FormWindowState.Maximized;

        Ribbon = new RibbonControl
        {
            RibbonStyle = RibbonControlStyle.Office2019,
            ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False,
            ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False,
            ShowToolbarCustomizeItem = false,
            ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden
        };
        StatusBar = new RibbonStatusBar(Ribbon);
        Ribbon.Items.Add(_status);
        StatusBar.ItemLinks.Add(_status);

        foreach (ModuleControl module in modules)
        {
            AddModule(module);
        }

        Controls.Add(_content);
        Controls.Add(Ribbon);
        Controls.Add(StatusBar);
    }

    private ModuleControl? ActiveModule =>
        Ribbon.SelectedPage is { } page && _modules.TryGetValue(page, out ModuleControl? module) ? module : null;

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Ribbon.SelectedPageChanged += async (_, _) => await ShowActiveModuleAsync();
        await ShowActiveModuleAsync();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        ModuleAction? action = ActiveModule?.ActionGroups
            .SelectMany(group => group.Actions)
            .FirstOrDefault(action => action.Shortcut != Keys.None && action.Shortcut == keyData);

        if (action is null)
        {
            return base.ProcessCmdKey(ref msg, keyData);
        }

        Execute(action);
        return true;
    }

    private void AddModule(ModuleControl module)
    {
        var page = new RibbonPage(module.Title);
        foreach (ModuleActionGroup group in module.ActionGroups)
        {
            var pageGroup = new RibbonPageGroup(group.Caption) { ShowCaptionButton = false };
            foreach (ModuleAction action in group.Actions)
            {
                pageGroup.ItemLinks.Add(CreateButton(action));
            }

            page.Groups.Add(pageGroup);
        }

        Ribbon.Pages.Add(page);
        _modules.Add(page, module);
        module.StateChanged += (_, _) => UpdateState();
    }

    private BarButtonItem CreateButton(ModuleAction action)
    {
        var button = new BarButtonItem
        {
            Caption = action.Caption,
            RibbonStyle = RibbonItemStyles.Large,
            Hint = action.Shortcut == Keys.None
                ? action.Caption
                : $"{action.Caption} ({new KeysConverter().ConvertToString(action.Shortcut)})"
        };
        button.ImageOptions.SvgImage = action.Icon;
        button.ItemClick += (_, _) => Execute(action);

        Ribbon.Items.Add(button);
        _buttons.Add((button, action));
        return button;
    }

    private async Task ShowActiveModuleAsync()
    {
        if (ActiveModule is not { } module)
        {
            return;
        }

        if (!_content.Controls.Contains(module))
        {
            _content.Controls.Add(module);
        }

        foreach (Control control in _content.Controls)
        {
            control.Visible = control == module;
        }

        UpdateState();
        await module.RefreshAsync();
        UpdateState();
    }

    /// <summary>Komutu çalıştırır. Bir komut bitmeden ikincisi başlamaz (ör. çift tıklama).</summary>
    private async void Execute(ModuleAction action)
    {
        if (_isExecuting || !action.IsEnabled)
        {
            return;
        }

        _isExecuting = true;
        try
        {
            await action.ExecuteAsync();
        }
        finally
        {
            _isExecuting = false;
            UpdateState();
        }
    }

    private void UpdateState()
    {
        foreach ((BarButtonItem button, ModuleAction action) in _buttons)
        {
            button.Enabled = action.IsEnabled;
        }

        _status.Caption = ActiveModule?.StatusText ?? string.Empty;
    }
}
