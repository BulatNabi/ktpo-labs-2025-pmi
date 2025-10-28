using _4317KTPO.Nabiullin.Lib.LogAn;
using FluentAssertions;
using NSubstitute;
namespace _4317KTPO.Nabiullin.UnitTest.Sample;

[TestFixture]
public class SampleNSubstituteTests
{
    [Test]
    public void Returns_ParticularArg_Works()
    {
        //Arrange
        IExtensionManager fakExtensionManager = Substitute.For<IExtensionManager>();
        fakExtensionManager.IsValid("validfile.txt").Returns(true);
        
        //Act
        bool result = fakExtensionManager.IsValid("validfile.txt");
        
        //Assert
        result.Should().BeTrue();
    }

    [Test]
    public void Returns_ArgAny_Works()
    {
        //Arrange
        IExtensionManager fakExtensionManager = Substitute.For<IExtensionManager>();
        fakExtensionManager.IsValid(Arg.Any<string>()).Returns(true);
        
        //Act
        bool result = fakExtensionManager.IsValid("anyfile.ext");
        
        //Assert
        result.Should().BeTrue();
        
    }

    [Test]
    public void Returns_ArgAny_Throws()
    {
        //Arrange
        IExtensionManager fakeExtensionManager = Substitute.For<IExtensionManager>();
        fakeExtensionManager.When(x => x.IsValid(Arg.Any<string>()))
            .Do(context => { throw new Exception("fake exception"); });
        
        //Act
        Action act = () => fakeExtensionManager.IsValid("anyfile.ext");

        //Assert
        act.Should().Throw<Exception>()
            .WithMessage("fake exception");
        
    }

    [Test]
    public void Received_ParticularArg_Saves()
    {
        //Arrange
        IWebService mockWebService = Substitute.For<IWebService>();
        
        //Act
        mockWebService.LogError("Поддельное сообщение");
        
        //Assert
        mockWebService.Received().LogError("Поддельное сообщение");
    }
    
}