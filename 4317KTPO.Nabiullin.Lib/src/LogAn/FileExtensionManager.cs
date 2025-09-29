namespace _4317KTPO.Nabiullin.Lib.LogAn;
using System.Text.Json;

/// <summary>Менеджер расширения файлов</summary>
public class FileExtensionManager : IExtensionManager
{
    private readonly List<string> _validExtensions;
    private readonly AppSettings _appSettings;
    /// <summary>Проверка правильности расширения</summary>

    public FileExtensionManager()
    {
        string jsonString = File.ReadAllText("C:\\Users\\булат\\RiderProjects\\4317KTPO.Nabiullin\\4317KTPO.Nabiullin.Service\\src\\LogAn\\appsettings.json");
        _appSettings = JsonSerializer.Deserialize<AppSettings>(jsonString);

        _validExtensions = _appSettings.ValidExtensions
            .Split(',')
            .Select(ext => ext.Trim())
            .ToList();
        
    }
    public bool IsValid(string fileName)
    {
        string extension = Path.GetExtension(fileName).TrimStart('.').ToLower();
        return _validExtensions.Contains(extension);
    }
}