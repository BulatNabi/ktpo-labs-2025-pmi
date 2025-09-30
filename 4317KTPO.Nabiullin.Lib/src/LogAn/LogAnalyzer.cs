namespace _4317KTPO.Nabiullin.Lib.LogAn;

/// <summary>Анализатор лог. файлов</summary>
public class LogAnalyzer
{
    /// <summary>Результат предыдущей проверки имени файла</summary>
    public bool WasLastFileNameValid { get; set; }
    
    /// <summary>Проверка правильности имени файла</summary>
    public bool IsValidLogFileName(string fileName)
    {
        WasLastFileNameValid = false;
        
        if(string.IsNullOrEmpty(fileName))
            throw new ArgumentNullException("Имя файла не было задано");
        
        if (!fileName.EndsWith(".SLF",StringComparison.CurrentCultureIgnoreCase))
            return false;
        
        WasLastFileNameValid = true;
        
        return true;
    }
}


