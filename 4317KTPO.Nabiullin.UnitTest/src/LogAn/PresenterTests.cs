using _4317KTPO.Nabiullin.Lib;

namespace _4317KTPO.Nabiullin.UnitTest.LogAn;
using _4317KTPO.Nabiullin.Lib.LogAn;
using NSubstitute;
using NSubstitute.Extensions;

[TestFixture]
public class PresenterTests
{
    [Test]
    public void ctor_WhenAnalyzed_CallsViewRender()
    {
        //Arrange
        FakeLogAnalyzer fakeLogAnalyzer = new FakeLogAnalyzer();
        IView mockView = Substitute.For<IView>();
        Presenter presenter = new Presenter(fakeLogAnalyzer, mockView);
        
        //Act
        fakeLogAnalyzer.CallRaiseAnalyzedEvent();
        
        //Assert
        mockView.Received().Render("Обработка завершена");
    }

    [Test]
    public void ctor_WhenAnalyzed_CallsViewRender_NSubstitute()
    {
        //Arrange
        ILogAnalyzer mockLogAnalyzer = Substitute.For<ILogAnalyzer>();
        IView mockView = Substitute.For<IView>();
        Presenter presenter = new Presenter(mockLogAnalyzer, mockView);
        
        //Act
        mockLogAnalyzer.Analyzed += Raise.Event<LogAnalyzerAction>();
        
        //Assert
        mockView.Received().Render("Обработка завершена");
    }
    
    
}

class FakeLogAnalyzer : LogAnalyzer
{
    public void CallRaiseAnalyzedEvent()
    {
        base.RaiseAnalyzedEvent();
    }
}