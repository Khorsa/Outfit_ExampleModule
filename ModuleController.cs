using System.Windows.Media.Imaging;
using ExampleModule.Commands;
using OutfitTool.API1;
using OutfitTool.API1.Dto;
using OutfitTool.API1.Logger;

namespace ExampleModule;

public class ModuleController: IModuleController
{
    public static ILogger? Logger;

    public void SetLanguage(string language)
    {
    }

    public void Init(ILogger logger)
    {
        Logger = logger;
    }

    public void Shutdown()
    {
    }

    public List<ICommand> GetCommandList()
    {
        return [new SendExampleLogMessage()];
    }

    public BitmapImage? GetTaskbarIcon()
    {
        return null;
    }

    public string? GetTaskbarIconText()
    {
        return null;
    }

    public Notification? PopNotification()
    {
        return null;
    }

    public void OpenSettings()
    {
    }
}