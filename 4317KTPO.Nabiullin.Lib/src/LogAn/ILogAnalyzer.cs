using _4317KTPO.Nabiullin.Lib.LogAn;

namespace _4317KTPO.Nabiullin.Lib;

public interface ILogAnalyzer
{
    public event LogAnalyzerAction Analyzed;
    public bool IsValidLogFileName(string fileName);
    public void Analyze(string fileName);
}