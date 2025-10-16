namespace _4317KTPO.Nabiullin.Lib.LogAn;

public class WebService : IWebService
{
    public void LogError(string message)
    {
        Console.WriteLine("WebService.LogError: " + message);
    }
}