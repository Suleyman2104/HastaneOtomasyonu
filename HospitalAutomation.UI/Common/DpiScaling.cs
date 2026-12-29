namespace HospitalAutomation.UI.Common;

/// <summary>
/// Ekranlar kodla kurulduğu için ölçüler %100 ölçeğe göre yazılır. Windows ölçeği farklıysa (ör. %125)
/// ölçüler ekran ilk açılırken bir kez büyütülür.
/// </summary>
public static class DpiScaling
{
    private const float DefaultDpi = 96F;

    public static void ScaleToScreen(this Control control)
    {
        float factor = control.DeviceDpi / DefaultDpi;
        if (factor > 1F)
        {
            control.Scale(new SizeF(factor, factor));
        }
    }
}
