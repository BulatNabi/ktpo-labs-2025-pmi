using _4317KTPO.Nabiullin.Lib.LogAn;
using FluentAssertions;
using NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace _4317KTPO.Nabiullin.UnitTest.LogAn;


[TestFixture]
public class LogAnalyzerTests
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
        FakeExtensionManager fakeManager = new FakeExtensionManager();
        fakeManager.WillBeValid = true;
        //...конфигурируем фабрику для создания поддельных объектов
        ExtensionManagerFactory.SetManager(fakeManager);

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
        FakeExtensionManager fakeManager = new FakeExtensionManager();
        fakeManager.WillBeValid = false;
        //...конфигурируем фабрику для создания поддельных объектов
        ExtensionManagerFactory.SetManager(fakeManager);
        
        LogAnalyzer log = new LogAnalyzer();

        //Act
        bool result = log.IsValidLogFileName("short.ext");

        //Assert
        result.Should().BeFalse();
    }
    
    [Test]
    public void IsValidFileName_ExtManagerThrowsException_ReturnsFalse()
    {
        //Arrange
        FakeExtensionManager fakeManager = new FakeExtensionManager();
        fakeManager.WillBeValid = false;
        //...конфигурируем фабрику для создания поддельных объектов
        ExtensionManagerFactory.SetManager(fakeManager);

        LogAnalyzer log = new LogAnalyzer();

        //Act
        bool result = log.IsValidLogFileName("short.ext");

        //Assert
        result.Should().BeFalse();
    }

    [Test]
    public void Analyze_TooShortFileName_CallsWebService()
    {
        //Arrange
        FakeWebService mockWebService = new FakeWebService();
        WebServiceFactory.SetWebService(mockWebService);
        LogAnalyzer log = new LogAnalyzer();
        string fileName = "short";
        
        //Act
        log.Analyze(fileName);

        //Assert
        mockWebService.LastError.Should().BeSameAs("Too short filename");
        
    }

    [Test]
    public void Analyze_WebServiceThrows_SendsEmail()
    {
        //Arrange
        FakeWebService stubWebService = new FakeWebService();
        WebServiceFactory.SetWebService(stubWebService);
        stubWebService.WillThrow = new Exception("Это подделка");   
        
        FakeEmailService mockEmailService = new FakeEmailService();
        EmailServiceFactory.SetEmailService(mockEmailService);
        
        LogAnalyzer log = new LogAnalyzer();
        string fileName = "short";
        
        //Act
        log.Analyze(fileName);

        //Assert
        mockEmailService.LastTo.Should().BeSameAs("someone@somewhere.com");
        mockEmailService.LastSubject.Should().BeSameAs("EmailServie error");
        mockEmailService.LastBody.Should().BeSameAs("Это подделка");
    }

    [Test]
    public void Analyze_WhenAnalyzes_FiredEvent()
    {
        //Arrange
        bool analyzedFired = false;
        LogAnalyzer log = new LogAnalyzer();
        log.Analyzed += delegate()
        {
            analyzedFired = true;
        };
        
        //Act
        log.Analyze("validfilename.ext");

        //Assert
        analyzedFired.Should().BeTrue();

    }
}
/// <summary>Поддельный менеджер расширений</summary>
internal class FakeExtensionManager : IExtensionManager
{
    /// <summary>
    /// Это поле позволяет настроить
    /// поддельный результат для метода IsValid
    /// </summary>
    public bool WillBeValid = true;
    
    /// <summary>
    /// Это поле позволяет настроить поддельное
    /// исключение вызываемое в методе IsValid
    /// </summary>
    public Exception WillThrow = null;
    
    public bool IsValid(string fileName)
    {
        if (WillThrow != null)
            throw WillThrow;
        
        return WillBeValid;
    }
}
/// <summary>Поддельная веб-служба</summary>
internal class FakeWebService : IWebService
{
    /// <summary>   
    /// Это поле запоминает состояние
    /// после вызова метода LogError при тестировании
    /// взаимодействия утверждения высказываются относительно
    /// </summary>
    public string LastError;
    
    
    /// <summary>
    /// Это поле позволяет настроить поддельное
    /// исключение вызываемое в методе LogError
    /// </summary>
    public Exception WillThrow = null;
    
    public void LogError(string message)
    {
        if (WillThrow != null)
            throw WillThrow;
        
        LastError = message;
    }
}

internal class FakeEmailService : IEmailService
{
    /// <summary>   
    /// Это поле запоминает состояние
    /// после вызова метода LogError при тестировании
    /// взаимодействия утверждения высказываются относительно
    /// </summary>
    public string LastTo;
    public string LastSubject;
    public string LastBody;
    
    
    /// <summary>
    /// Это поле позволяет настроить поддельное
    /// исключение вызываемое в методе IsValid
    /// </summary>
    public Exception WillThrow = null;

    public void SendEmail(string to, string subject, string body)
    {
        LastTo = to;
        LastSubject = subject;
        LastBody = body;
    }
}