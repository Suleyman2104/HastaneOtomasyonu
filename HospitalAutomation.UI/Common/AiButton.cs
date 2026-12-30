using DevExpress.XtraEditors;

namespace HospitalAutomation.UI.Common;

/// <summary>Yapay zekâ isteği başlatan düğme. Yanıt beklenirken "Durdur" düğmesine dönüşür.</summary>
public sealed class AiButton : SimpleButton
{
    private readonly string _caption;
    private readonly Func<CancellationToken, Task> _request;
    private CancellationTokenSource? _cancellation;

    public AiButton(string caption, Func<CancellationToken, Task> request)
    {
        _caption = caption;
        _request = request;
        Text = caption;
        ImageOptions.SvgImage = Icons.Idea;
        ImageOptions.SvgImageSize = new Size(18, 18);
        ImageOptions.ImageToTextAlignment = ImageAlignToText.LeftCenter;
    }

    protected override async void OnClick(EventArgs e)
    {
        base.OnClick(e);

        if (_cancellation is not null)
        {
            _cancellation.Cancel();
            return;
        }

        using var cancellation = new CancellationTokenSource();
        _cancellation = cancellation;
        Text = "Yanıt bekleniyor... (durdurmak için tıklayınız)";
        try
        {
            await _request(cancellation.Token);
        }
        finally
        {
            _cancellation = null;
            Text = _caption;
        }
    }

    /// <summary>Ekran kapanırsa bekleyen istek de iptal edilir.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _cancellation?.Cancel();
        }

        base.Dispose(disposing);
    }
}
