namespace _4317KTPO.Nabiullin.Lib.LogAn;

public class LogAnalyzer
{
    public bool WasLastFileNameValid { get; set; }
    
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