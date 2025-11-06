using _4317KTPO.Nabiullin.Lib.LogAn;
using Castle.Windsor;

namespace _4317KTPO.Nabiullin.Lib.Common;

public class CastleFactory
{
    /// <summary> Контейнер </summary>
    public static IWindsorContainer container { get; private set; }

    static CastleFactory()
    {
        //создаем объект контейнер
        container = new WindsorContainer();
    }
}