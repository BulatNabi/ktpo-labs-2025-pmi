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

    ///<summary>Анализировать лог. файл</summary>
    ///<param name="fileName"></param>
    public void Analyze(string fileName)
    {
        if (fileName.Length < 8)
        {
            try
            {
                IWebService srv = WebServiceFactory.Create();
                srv.LogError("Too short filename");
            }
            catch (Exception e)
            {
                IEmailService emailService = EmailServiceFactory.Create();
                emailService.SendEmail("someone@somewhere.com", "EmailServie error", e.Message);
            }
        }
    }
}