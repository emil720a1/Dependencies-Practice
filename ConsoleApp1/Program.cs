using Microsoft.Extensions.DependencyInjection;

IServiceCollection services = new ServiceCollection();

services.AddScoped<NotificationService>();
services.AddTransient<IMessageService, EmailService>();
services.AddTransient<ILogger, ConsoleLogger>();
services.AddTransient<IDatabase ,PostgresDatabase>();

var serviceProvider = services.BuildServiceProvider();

using (var scope = serviceProvider.CreateScope())
{
    var scopeProvider = scope.ServiceProvider;
    var notificationService1 = scopeProvider.GetRequiredService<NotificationService>();
    notificationService1.Notify();
    
    var notificationService2 = scopeProvider.GetRequiredService<NotificationService>();
    notificationService2.Notify();
}

using (var scope = serviceProvider.CreateScope())
{
    var scopeProvider = scope.ServiceProvider;
    
    var notificationService1 = scopeProvider.GetRequiredService<NotificationService>();
    notificationService1.Notify();
}

using (var scope = serviceProvider.CreateScope())
{
    var scopeProvider = scope.ServiceProvider;
    var notificationService1 = scopeProvider.GetRequiredService<NotificationService>();
    notificationService1.Notify();
}

Console.ReadLine();

class NotificationService
{
    private int count = 0;
    private readonly IMessageService _messageService;

    public NotificationService(IMessageService messageService)
    {
        _messageService = messageService;
    }
    public void Notify()
    {
        _messageService.SendMessage("Hello");
        Console.WriteLine(count);
        count++;
    }

    public void NotifyAll()
    {
        
        _messageService.SendMessage("Hello");
    }
}

interface IMessageService
{
    void SendMessage(string message);
}

class EmailService : IMessageService
{
    private readonly ILogger _logger;
    private readonly IDatabase _database;
    public EmailService(ILogger logger, IDatabase database)
    {
        _logger = logger;
        _database = database;
    }
    public void SendMessage(string message)
    {
        Console.WriteLine("Email -" + message);

        _database.Save();
        _logger.Log("Сообщение успешно отправлено");
    }
    
}

class TelegramService : IMessageService
{
    public void SendMessage(string message)
    {
        Console.WriteLine("Telegram - " + message);
    }
}

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine(message);
    }
}

public class PostgresDatabase : IDatabase
{
    private readonly ILogger _logger;
    public PostgresDatabase(ILogger logger)
    {
        _logger = logger;
    }
    
    public void Save()
    {
        Console.WriteLine("Данные сохранены");
        _logger.Log("Сообщение успешно отправлено");
    }
}

