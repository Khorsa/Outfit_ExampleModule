using OutfitTool.API1;
using OutfitTool.API1.Dto;

namespace ExampleModule;

internal class ModuleInfo : IModuleInfo
{
    public string Name => "example_module";
    public string DisplayName => "ExampleModule";
    public string AssemblyName => "ExampleModule";
    public string Description => "Пример модуля OutfitTool";
    public ModuleVersion Version => new ModuleVersion(1, 0, "example");
    public string Changes => "Первая версия";
    public string Author => "Stolyarov Roman";
    public string AuthorContacts => "rshome@mail.ru";
    public int RequireApiVersion => 1;
}