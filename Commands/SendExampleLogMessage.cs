using System.Windows;
using OutfitTool.API1;
using OutfitTool.API1.Dto;

namespace ExampleModule.Commands;

public class SendExampleLogMessage: ICommand
{
    public string Name => "SendExampleLogMessage";
    public string Description => "Example command log message";
    public CommandContextMenu? ContextMenu => GetContextMenu();

    private CommandContextMenu GetContextMenu()
    {
        return new CommandContextMenu("Example log message", null);
    }

    public void Run()
    {
        ModuleController.Logger?.Info("Example log message");
    }
}