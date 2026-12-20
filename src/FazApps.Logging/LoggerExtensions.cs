using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;

namespace FazApps.Logging;

public static class LoggerExtensions
{
    public static void LogDebugMember(this ILogger logger, string message, [CallerMemberName] string memberName = "")
    {
        logger.LogMember(message, LogLevel.Debug, memberName);
    }
    
    public static void LogDebugMemberDetails(this ILogger logger, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        logger.LogMemberDetails(message, LogLevel.Debug, memberName, sourceFilePath, sourceLineNumber);
    }
    
    public static void LogInfoMember(this ILogger logger, string message, [CallerMemberName] string memberName = "")
    {
        logger.LogMember(message, LogLevel.Information, memberName);
    }
    
    public static void LogInfoMemberDetails(this ILogger logger, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        logger.LogMemberDetails(message, LogLevel.Information, memberName, sourceFilePath, sourceLineNumber);
    }
    
    public static void LogWarningMember(this ILogger logger, string message, [CallerMemberName] string memberName = "")
    {
        logger.LogMember(message, LogLevel.Warning, memberName);
    }
    
    public static void LogWarningMemberDetails(this ILogger logger, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        logger.LogMemberDetails(message, LogLevel.Warning, memberName, sourceFilePath, sourceLineNumber);
    }
    
    public static void LogErrorMember(this ILogger logger, string message, [CallerMemberName] string memberName = "")
    {
        logger.LogMember(message, LogLevel.Error, memberName);
    }
    
    public static void LogErrorMemberDetails(this ILogger logger, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        logger.LogMemberDetails(message, LogLevel.Error, memberName, sourceFilePath, sourceLineNumber);
    }
    
    public static void LogCriticalMember(this ILogger logger, string message, [CallerMemberName] string memberName = "")
    {
        logger.LogMember(message, LogLevel.Critical, memberName);
    }
    
    public static void LogCriticalMemberDetails(this ILogger logger, string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        logger.LogMemberDetails(message, LogLevel.Critical, memberName, sourceFilePath, sourceLineNumber);
    }

    public static void LogMember(this ILogger logger, string message, LogLevel logLevel, [CallerMemberName] string memberName = "")
    {
        logger.Log(logLevel, $"[{memberName}] {message}");
    }
    
    public static void LogMemberDetails(this ILogger logger, string message, LogLevel logLevel, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
    {
        logger.Log(logLevel, $"[{memberName}] {message}\n({sourceFilePath}:{sourceLineNumber})");
    }
}