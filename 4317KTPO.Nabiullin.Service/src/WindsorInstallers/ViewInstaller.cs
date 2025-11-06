using _4317KTPO.Nabiullin.Lib.LogAn;
using _4317KTPO.Nabiullin.Lib.SampleCommands;
using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;

namespace _4317KTPO.Nabiullin.Service.WindsorInstallers;

public class ViewInstaller : IWindsorInstaller
{
    public void Install(IWindsorContainer container, IConfigurationStore store)
    {
        container.Register(Component.For<IView>().ImplementedBy<ConsoleView>().LifestyleTransient());
    }
}