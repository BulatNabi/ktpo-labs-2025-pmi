namespace _4317KTPO.Nabiullin.Lib.LogAn;

/// <summary>Анализ лог. файлов</summary>
public class LogAnalyzer
{
    
    
    ///<summary>Проверка правильности расширения</summary>
    public bool IsValidLogFileName(string fileName)
    {
        try
        {
            return ExtensionManagerFactory.customManager.IsValid(fileName);
        }
        catch (Exception e)
        {
            return false;
        }
        
    }
}