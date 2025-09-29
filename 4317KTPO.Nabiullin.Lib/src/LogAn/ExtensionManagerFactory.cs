namespace _4317KTPO.Nabiullin.Lib.LogAn;

/// <summary>Фабрика диспетчеров расширений файлов</summary>
public static class ExtensionManagerFactory
{
    public static IExtensionManager customManager = null;

    /// <summary>Создание объектов</summary>
    public static IExtensionManager Create()
    {
        if (customManager != null)
            return customManager;

        return new FileExtensionManager();
    }
    
    
    /// <summary>Метод позволит тестам контроллировать
    /// что возвращает фабрика
    /// </summary>
    public static void SetManager(IExtensionManager manager)
    {
        customManager = manager;
    }
}