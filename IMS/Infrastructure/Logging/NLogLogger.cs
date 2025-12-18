using IMS.Application.Interfaces;
using NLog;
using ILogger = IMS.Application.Interfaces.ILogger;

namespace IMS.Infrastructure.Logging;

public class NLogLogger : ILogger
{
    private readonly Logger _logger = LogManager.GetCurrentClassLogger();

    public void Info(string msg) => _logger.Info(msg);
    public void Warn(string msg) => _logger.Warn(msg);
    public void Error(string msg) => _logger.Error(msg);
}