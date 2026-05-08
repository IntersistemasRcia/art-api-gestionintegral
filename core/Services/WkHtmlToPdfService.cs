using core.Contracts;
using WkHtmlToPdfDotNet;
using WkHtmlToPdfDotNet.Contracts;

namespace core.Services;

public class WkHtmlToPdfService : IWkHtmlToPdfService
{
    private readonly IConverter _converter;
    private Action<GlobalSettings> _globalSettings = null;
    private Action<ObjectSettings, int> _objectSettings = null;

    public WkHtmlToPdfService(IConverter converter)
    {
        _converter = converter;
    }

    public IWkHtmlToPdfService GlobalSettings(Action<GlobalSettings> globalSettingsEditor)
    {
        _globalSettings = globalSettingsEditor;
        return this;
    }

    public IWkHtmlToPdfService ObjectSettings(Action<ObjectSettings, int> objectSettingsEditor)
    {
        _objectSettings = objectSettingsEditor;
        return this;
    }

    public byte[] CreatePdf(string html)
    {
        var doc = new HtmlToPdfDocument()
        {
            GlobalSettings = new GlobalSettings()
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings() { Top = 10, Bottom = 10, Left = 10, Right = 10 },
            },
            Objects = {
                new ObjectSettings() {
                    HtmlContent = html,
                    WebSettings = { DefaultEncoding = "utf-8" },
                }
            }
        };

        if (_globalSettings != null)
            _globalSettings(doc.GlobalSettings);

        if (_objectSettings != null)
        {
            for (int i = 0; i < doc.Objects.Count; i++)
            {
                _objectSettings(doc.Objects[i], i);
            }
        }

        return _converter.Convert(doc);
    }
}
