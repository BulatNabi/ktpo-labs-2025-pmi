using _4317KTPO.Nabiullin.Lib.LogAn;

namespace _4317KTPO.Nabiullin.Lib.SampleCommands;

public class SecondCommand : ISampleCommand
{
    private readonly IView _view;
    private int _executeCounter = 0;
    
    public SecondCommand(IView view)
    {
        _view = view;
    }
    
    public void Execute()
    {
        _executeCounter++;
        throw new Exception("Ошибка из SecondCommand");
        //_view.Render(this.GetType().ToString() + "\n ExecuteCounter = " + _executeCounter);
    }
}
