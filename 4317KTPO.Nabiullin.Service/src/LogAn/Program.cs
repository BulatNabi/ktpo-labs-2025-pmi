using System.Globalization;
using _4317KTPO.Nabiullin.Lib.LogAn;

IExtensionManager mng = new FileExtensionManager();
ExtensionManagerFactory.SetManager(mng);
LogAnalyzer log = new LogAnalyzer();

string filename1 = "file1.docx";
string filename2 = "file1.foo";
string filename3 = "file1.xlsx";

bool result1 = log.IsValidLogFileName(filename1);
bool result2 = log.IsValidLogFileName(filename2);
bool result3 = log.IsValidLogFileName(filename3);

Console.WriteLine($"{filename1} - {result1}\n{filename2} - {result2}\n{filename3} - {result3}");