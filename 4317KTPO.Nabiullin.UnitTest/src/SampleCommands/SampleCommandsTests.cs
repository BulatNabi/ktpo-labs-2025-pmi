using _4317KTPO.Nabiullin.Lib.LogAn;
using _4317KTPO.Nabiullin.Lib.SampleCommands;
using NSubstitute;

namespace _4317KTPO.Nabiullin.UnitTest.SampleCommands;

public class SampleCommandsTests
{
    [Test]
    public void FirstCommand_CallsExecute_CallsRender()
    {
        //Arrange
        IView mockView = Substitute.For<IView>();
        ISampleCommand sampleCommand = new FirstCommand(mockView);
        
        //Act
        sampleCommand.Execute();
        
        //Assert
        mockView.Received().Render(Arg.Any<string>());
    }
    [Test]
    public void SampleCommandDecorator_CallsDecoratorExecute_CallsExecute()
    {
        //Arrange
        IView mockView = Substitute.For<IView>();
        ISampleCommand sampleCommand = Substitute.For<ISampleCommand>();
        SampleCommandDecorator sampleCommandDecorator = new SampleCommandDecorator(sampleCommand, mockView);
        
        //Act
        sampleCommandDecorator.Execute();
        
        //Assert
        sampleCommand.Received().Execute();
    }
    
    [Test]
    public void SampleCommandDecorator_CallsExecute_CallsRender()
    {
        //Arrange
        IView mockView = Substitute.For<IView>();
        ISampleCommand sampleCommand = Substitute.For<ISampleCommand>();
        SampleCommandDecorator sampleCommandDecorator = new SampleCommandDecorator(sampleCommand, mockView);
        
        //Act
        sampleCommandDecorator.Execute();
        
        //Assert
        mockView.Received().Render(Arg.Any<string>());
    }
    
    [Test]
    public void ExceptionHandlerDecorator_CallsDecoratorExecute_CallsExecute()
    {
        //Arrange
        IView mockView = Substitute.For<IView>();
        ISampleCommand sampleCommand = Substitute.For<ISampleCommand>();
        ExceptionHandlerDecorator exceptionHandlerDecorator = new ExceptionHandlerDecorator(sampleCommand, mockView);
        
        //Act
        exceptionHandlerDecorator.Execute();
        
        //Assert
        sampleCommand.Received().Execute();
    }
    
    [Test]
    public void ExceptionHandlerDecorator_ThrowException_CatchException()
    {
        //Arrange
        IView mockView = Substitute.For<IView>();
        ISampleCommand sampleCommand = new SecondCommand(mockView);
        ExceptionHandlerDecorator exceptionHandlerDecorator = new ExceptionHandlerDecorator(sampleCommand, mockView);
        
        //Act
        exceptionHandlerDecorator.Execute();
        
        //Assert
        mockView.Received().Render(Arg.Any<string>());
    }
}