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
    public void IsValidFileName_BadExtension_ReturnsFalse()
    {
        //Arrange
        LogAnalyzer analyzer = new LogAnalyzer();
        
        //Act
        bool result = analyzer.IsValidLogFileName("filewithbadextension.foo");
    
        //Assert
        result.Should().BeFalse();
    }
    
    [Test]
    public void IsValidFileName_GodExtensionUppercase_ReturnsTrue()
    {
        //Arrange
        LogAnalyzer analyzer = new LogAnalyzer();
        
        //Act
        bool result = analyzer.IsValidLogFileName("filewithbadextension.SLF");
    
        //Assert
        result.Should().BeTrue();
    }
    
    [Test]
    public void IsValidFileName_GodExtensionLowercase_ReturnsTrue()
    {
        //Arrange
        LogAnalyzer analyzer = new LogAnalyzer();
        
        //Act
        bool result = analyzer.IsValidLogFileName("filewithbadextension.slf");
    
        //Assert
        result.Should().BeTrue();
    }
    
    [TestCase("filewithvalidextension.SLF")]
    [TestCase("filewithvalidextension.slf")]
    public void IsValidFileName_ValidExtension_ReturnsTrue(string fileName)
    {
        //Arrange
        LogAnalyzer analyzer = new LogAnalyzer();
        
        //Act
        bool result = analyzer.IsValidLogFileName(fileName);
    
        //Assert
        result.Should().BeTrue();
    }
    [Test]
    public void IsValidFileName_EmptyFileName_Throws()
    {
        //Arrange
        LogAnalyzer analyzer = new LogAnalyzer();
        
        //Act
        var result = Assert.Catch<Exception>(()=> analyzer.IsValidLogFileName(""));
    
        //Arrange
        Assert.That(result.Message, Does.Contain("Имя файла не было задано"));
    }
    
    [TestCase("badfile.foo", false)]
    [TestCase("goodfile.slf", true)]
    public void IsValidFileName_WhenCalled_ChangeWastLastFileNameValid(string filename, bool expected)
    {
        //Arrange
        LogAnalyzer analyzer = new LogAnalyzer();
        
        //Act
        var result = analyzer.IsValidLogFileName(filename);
        
        //Arrange
        analyzer.WasLastFileNameValid.Should().Be(expected);
    }
}