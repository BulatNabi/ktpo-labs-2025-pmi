namespace _4317KTPO.Nabiullin.Lib.LogAn;

public class Presenter
{
    private ILogAnalyzer _logAnalyzer;
    private IView _view;

    public Presenter(ILogAnalyzer logAnalyzer, IView view)
    {
        _logAnalyzer = logAnalyzer;
        _view = view;

        _logAnalyzer.Analyzed += OnLogAnalyzed;
    }

    private void OnLogAnalyzed()
    {
        _view.Render("Обработка завершена");
    }
    
}
