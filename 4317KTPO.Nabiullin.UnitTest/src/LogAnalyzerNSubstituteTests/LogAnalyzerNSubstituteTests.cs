using _4317KTPO.Nabiullin.Lib.LogAn;
using FluentAssertions;
using NSubstitute;

namespace _4317KTPO.Nabiullin.UnitTest.LogAnalyzerNSubstituteTests;

[TestFixture]
public class LogAnalyzerNSubstituteTests
{

    [TearDown]
    public void AfterEachTest()
    {
        ExtensionManagerFactory.SetManager(null);
        WebServiceFactory.SetWebService(null);
        EmailServiceFactory.SetEmailService(null);
    }
    
    
    [Test]
    public void IsValidFileName_NameSupportedExtension_ReturnsTrue()
    {
        //Arrange
        IExtensionManager fakeExtensionManager = Substitute.For<IExtensionManager>();
        fakeExtensionManager.IsValid("short.ext").Returns(true);
        ExtensionManagerFactory.SetManager(fakeExtensionManager);
        
        LogAnalyzer log = new LogAnalyzer();
        
        //Act
        bool result = log.IsValidLogFileName("short.ext");

        //Assert
        result.Should().BeTrue();
    }
    
    [Test]
    public void IsValidFileName_NotSupportedExtension_ReturnsFalse()
    {
        //Arrange
        IExtensionManager fakeExtensionManager = Substitute.For<IExtensionManager>();
        fakeExtensionManager.IsValid("invalid.ext").Returns(false);
        ExtensionManagerFactory.SetManager(fakeExtensionManager);
        
        LogAnalyzer log = new LogAnalyzer();
        
        //Act
        bool result = log.IsValidLogFileName("invalid.ext");

        //Assert
        result.Should().BeFalse();
    }
    
    [Test]
    public void IsValidFileName_ExtManagerThrowsException_ReturnsFalse()
    {
        //Arrange
        IExtensionManager fakeExtensionManager = Substitute.For<IExtensionManager>();
        fakeExtensionManager.When(x => x.IsValid(Arg.Any<string>()))
            .Do(context => { throw new Exception("fake exception"); });
        ExtensionManagerFactory.SetManager(fakeExtensionManager);
        
        LogAnalyzer log = new LogAnalyzer();
        //Act
        bool result = log.IsValidLogFileName("throws.rxt");

        //Assert
        result.Should().BeFalse();
    }
    
    [Test]
    public void Analyze_TooShortFileName_CallsWebService()
    {
        //Arrange
        IWebService mockWebService = Substitute.For<IWebService>();
        WebServiceFactory.SetWebService(mockWebService);
        LogAnalyzer log = new LogAnalyzer();
        string fileName = "short";
        
        //Act
        log.Analyze(fileName);
    
        //Assert
        mockWebService.Received().LogError("Too short filename");

    }
    
    [Test]
    public void Analyze_WebServiceThrows_SendsEmail()
    {
        //Arrange
        IWebService stubWebService = Substitute.For<IWebService>();
        stubWebService.When(x => x.LogError(Arg.Any<string>()))
            .Do(context => { throw new Exception("Это подделка"); });
        WebServiceFactory.SetWebService(stubWebService);  
        
        IEmailService mockEmailService = Substitute.For<IEmailService>();
        EmailServiceFactory.SetEmailService(mockEmailService);
        
        LogAnalyzer log = new LogAnalyzer();
        string fileName = "short";
        
        //Act
        log.Analyze(fileName);
    
        //Assert
        mockEmailService.Received().SendEmail("someone@somewhere.com", "EmailServie error", "Это подделка");
    }
}

