using WkHtmlToPdfDotNet;

namespace core.Contracts;

public interface IWkHtmlToPdfService : IPdfService
{
    IWkHtmlToPdfService GlobalSettings(Action<GlobalSettings> globalSettingsEditor);
    IWkHtmlToPdfService ObjectSettings(Action<ObjectSettings, int> objectSettingsEditor);
}
