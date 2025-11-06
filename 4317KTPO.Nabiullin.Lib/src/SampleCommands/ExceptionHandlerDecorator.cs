using _4317KTPO.Nabiullin.Lib.LogAn;

namespace _4317KTPO.Nabiullin.Lib.SampleCommands;

public class ExceptionHandlerDecorator : ISampleCommand
{
    private readonly ISampleCommand _sampleCommand;
    private readonly IView _view;
    
    public ExceptionHandlerDecorator(ISampleCommand sampleCommand, IView view)
    {
        _sampleCommand = sampleCommand;
        _view = view;
    }

    public void Execute()
    {
        _view.Render("Начало: " + this.GetType().ToString());
        try
        {
            _sampleCommand.Execute();
        }
        catch(Exception ex)
        {
            _view.Render("Отловлена ошибка: " + ex.Message);
        }
        finally
        {
            _view.Render("Конец: " + this.GetType().ToString());
        }
    }
}