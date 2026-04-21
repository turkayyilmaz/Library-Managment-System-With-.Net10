using Library.Services.Abstracts;
using NLog;
namespace Library.Services.Concretes;
public class ServiceLogger : ILoggerService
{
    private readonly Logger _logger;
    public ServiceLogger()
    {
        _logger = LogManager.GetCurrentClassLogger();
    }
    public void Info(string message)
    {
        _logger.Info(message);
    }
    public void Warn(string message)
    {
        _logger.Warn(message);
    }
    public void Error(string message)
    {
        _logger.Error(message);
    }
    public void Error(string message, Exception ex)
    {
        _logger.Error(ex, message);
    }
    public void Debug(string message)
    {
        _logger.Debug(message);
    }
    public void Fatal(string message)
    {
        _logger.Fatal(message);
    }
}