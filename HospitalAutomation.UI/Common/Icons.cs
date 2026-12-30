using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace HospitalAutomation.UI.Common;

/// <summary>Uygulamada kullanılan simgeler. Komut simgeleri DevExpress'in hazır simge kitaplığından gelir.</summary>
public static class Icons
{
    public static SvgImage Hospital =>
        SvgImage.FromResources("HospitalAutomation.UI.Assets.hospital.svg", typeof(Icons).Assembly);
    public static SvgImage Add => Get("icon%20builder/actions_add");
    public static SvgImage Edit => Get("icon%20builder/actions_edit");
    public static SvgImage Delete => Get("icon%20builder/actions_trash");
    public static SvgImage Undo => Get("icon%20builder/actions_undo");
    public static SvgImage Refresh => Get("icon%20builder/actions_refresh");
    public static SvgImage Approve => Get("icon%20builder/actions_checkcircled");
    public static SvgImage Cancel => Get("icon%20builder/actions_deletecircled");
    public static SvgImage Absent => Get("icon%20builder/actions_removecircled");
    public static SvgImage Excel => Get("export/exporttoxlsx");
    public static SvgImage Pdf => Get("export/exporttopdf");
    public static SvgImage Print => Get("print/print");
    public static SvgImage Report => Get("business%20objects/bo_report");
    public static SvgImage History => Get("business%20objects/bo_audit_changehistory");
    public static SvgImage Appointment => Get("scheduling/newappointment");
    public static SvgImage Examination => Get("business%20objects/bo_resume");
    public static SvgImage Prescription => Get("business%20objects/bo_note");
    public static SvgImage Idea => Get("icon%20builder/business_idea");
    public static SvgImage Key => Drawings.Get("key");
    public static SvgImage SignOut => Drawings.Get("sign-out");
    public static SvgImage Copy => Get("icon%20builder/actions_copy");

    private static SvgImage Get(string name) => ImageResourceCache.Default.GetSvgImage($"svgimages/{name}.svg");
}
