using _4317KTPO.Nabiullin.Lib.LogAn;

namespace _4317KTPO.Nabiullin.Lib.SampleCommands;

public class ConsoleView : IView
{
    public void Render(string text)
    {
        Console.WriteLine(text);
    }
}