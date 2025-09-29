namespace _4317KTPO.Nabiullin.Lib.LogAn;

/// <summary>Анализ лог. файлов</summary>
public class LogAnalyzer
{
    IExtensionManager _extensionManager;

    public LogAnalyzer(IExtensionManager extensionManager)
    {
        _extensionManager = extensionManager;
    }
    ///<summary>Проверка правильности расширения</summary>
    public bool IsValidLogFileName(string fileName)
    {
        try
        {
            return _extensionManager.IsValid(fileName);
        }
        catch (Exception e)
        {
            return false;
        }
        
    }
}