using System.Globalization;
using _4317KTPO.Nabiullin.Lib.Common;
using _4317KTPO.Nabiullin.Lib.LogAn;
using _4317KTPO.Nabiullin.Lib.SampleCommands;
using _4317KTPO.Nabiullin.Service.WindsorInstallers;

CastleFactory.container.Install(new SampleCommandInstaller(), new ViewInstaller());

for (int i = 0; i < 3; i++)
{
    ISampleCommand someCommand = CastleFactory.container.Resolve<ISampleCommand>();
    someCommand.Execute();
}