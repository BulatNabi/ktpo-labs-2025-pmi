using _4317KTPO.Nabiullin.Lib.LogAn;
using FluentAssertions;
using NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace _4317KTPO.Nabiullin.UnitTest.LogAn;


[TestFixture]
public class LogAnalyzerTests
{
    [Test]
    public void IsValidFileName_NameSupportedExtension_ReturnsTrue()
    {
        //Arrange
        FakeExtensionManager fakeManager = new FakeExtensionManager();
        fakeManager.WillBeValid = true;

        LogAnalyzer log = new LogAnalyzer(fakeManager);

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

        LogAnalyzer log = new LogAnalyzer(fakeManager);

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

        LogAnalyzer log = new LogAnalyzer(fakeManager);

        //Act
        bool result = log.IsValidLogFileName("short.ext");

        //Assert
        result.Should().BeFalse();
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