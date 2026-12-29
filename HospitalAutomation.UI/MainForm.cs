using DevExpress.XtraBars.Ribbon;

namespace HospitalAutomation.UI;

/// <summary>Uygulamanın ana penceresi. Menü ve modül ekranları Faz 4'te eklenecek.</summary>
public class MainForm : RibbonForm
{
    public MainForm()
    {
        Text = "Hastane Otomasyonu";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1280, 720);
    }
}
