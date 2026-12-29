using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace HospitalAutomation.UI.Modules;

/// <summary>İstatistik ekranının üstündeki tek sayılık özet kutusu.</summary>
public sealed class KpiCard : PanelControl
{
    private readonly LabelControl _value = new() { Dock = DockStyle.Fill, AutoSizeMode = LabelAutoSizeMode.None, Text = "-" };

    public KpiCard(string caption)
    {
        Dock = DockStyle.Fill;
        Padding = new Padding(14, 8, 14, 8);

        var title = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.None,
            Height = 22,
            Text = caption
        };
        _value.Appearance.FontSizeDelta = 13;
        _value.Appearance.TextOptions.VAlignment = VertAlignment.Center;

        Controls.Add(_value);
        Controls.Add(title);
    }

    public void SetValue(int value) => _value.Text = value.ToString("N0");
}
