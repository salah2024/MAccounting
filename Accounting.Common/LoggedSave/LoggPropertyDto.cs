using Microsoft.Extensions.Logging;

namespace Accounting.Common.LoggedSave;

public class LoggPropertyDto
{
    public string Message { get; set; }
    public string Url { get; set; }
    public string Logger { get; set; }
    public LogLevel logLevel { get; set; }
    public string ApplicationName { get; set; }
}