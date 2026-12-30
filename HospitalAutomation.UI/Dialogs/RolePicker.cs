using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Üye olurken görevin seçildiği, yan yana duran resimli düğmeler. Her zaman tam olarak biri seçilidir.</summary>
public sealed class RolePicker : TablePanel
{
    private const int GroupIndex = 1;

    public RolePicker(IReadOnlyList<UserRole> roles)
    {
        SelectedRole = roles[0];
        Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 100F));
        foreach (UserRole role in roles)
        {
            Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 100F));
            CheckButton button = CreateButton(role);
            Controls.Add(button);
            SetCell(button, 0, Columns.Count - 1);
        }
    }

    public event EventHandler? SelectedRoleChanged;

    public UserRole SelectedRole { get; private set; }

    private CheckButton CreateButton(UserRole role)
    {
        var button = new CheckButton
        {
            Text = role.GetDisplayName(),
            Dock = DockStyle.Fill,
            GroupIndex = GroupIndex,
            Checked = role == SelectedRole
        };
        button.ImageOptions.SvgImage = Drawings.Get(Avatars.For(role));
        button.ImageOptions.SvgImageSize = LogicalToDeviceUnits(new Size(36, 36));
        button.ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
        button.ImageOptions.ImageToTextIndent = LogicalToDeviceUnits(10);
        button.ImageOptions.SvgImageColorizationMode = SvgImageColorizationMode.None;
        button.CheckedChanged += (_, _) =>
        {
            if (button.Checked)
            {
                SelectedRole = role;
                SelectedRoleChanged?.Invoke(this, EventArgs.Empty);
            }
        };
        return button;
    }
}
