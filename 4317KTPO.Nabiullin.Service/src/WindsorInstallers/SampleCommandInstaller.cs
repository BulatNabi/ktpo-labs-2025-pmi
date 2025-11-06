using _4317KTPO.Nabiullin.Lib.SampleCommands;
using Castle.MicroKernel.Registration;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.Windsor;
namespace _4317KTPO.Nabiullin.Service.WindsorInstallers;


public class SampleCommandInstaller : IWindsorInstaller
{
    public void Install(IWindsorContainer container, IConfigurationStore store)
    {
        container.Register(
            Component.For<ISampleCommand>().ImplementedBy<SampleCommandDecorator>().LifestyleSingleton(),
            Component.For<ISampleCommand>().ImplementedBy<ExceptionHandlerDecorator>().LifestyleSingleton(),
            Component.For<ISampleCommand>().ImplementedBy<SecondCommand>().LifestyleSingleton());
    }
}