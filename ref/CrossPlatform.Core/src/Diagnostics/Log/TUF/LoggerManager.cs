using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF;

public class LoggerManager
{
    private static readonly Lazy<LoggerManager> _instance = new Lazy<LoggerManager>(() => new LoggerManager());

    public static LoggerManager Instance => _instance.Value;

    public static ITrnTUFLoggerManagerAdapter Adapter { get; set; }

    public static LoggerManager GetInstance()
    {
        return _instance.Value;
    }

    public static void ChangeInstanceSettings(LoggerType loggerType, bool enabled, LoggerLevel minLevel, LoggerLevel maxLevel)
    {
        Adapter.ChangeInstanceSettings(loggerType, enabled, minLevel, maxLevel);
    }

    public ITrnTUFLoggerAdapter GetLogger(LoggerType loggerType)
    {
        return Adapter.GetLogger(loggerType);
    }

    public static void Debug(string message, params object[] args)
    {
        Adapter.Debug(message, args);
    }

    public static void DebugPart(string forceIDN, string part, string message, params object[] args)
    {
        Adapter.DebugPart(forceIDN, part, message, args);
    }

    public static void Error(Exception exception)
    {
        Adapter.Error(exception);
    }

    public static void Error(string message, params object[] args)
    {
        Adapter.Error(message, args);
    }

    public static void Error(string message, Exception exception, params object[] args)
    {
        Adapter.Error(message, exception, args);
    }

    public static void ErrorPart(string forceIDN, string part, Exception exception)
    {
        Adapter.ErrorPart(forceIDN, part, exception);
    }

    public static void ErrorPart(string forceIDN, string part, string message, params object[] args)
    {
        Adapter.ErrorPart(forceIDN, part, message, args);
    }

    public static void ErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        Adapter.ErrorPart(forceIDN, part, message, exception, args);
    }

    public static void Fatal(string message, params object[] args)
    {
        Adapter.Fatal(message, args);
    }

    public static void Fatal(string message, Exception exception, params object[] args)
    {
        Adapter.Fatal(message, exception, args);
    }

    public static void FatalPart(string forceIDN, string part, string message, params object[] args)
    {
        Adapter.FatalPart(forceIDN, part, message, args);
    }

    public static void FatalPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        Adapter.FatalPart(forceIDN, part, message, exception, args);
    }

    public static void Info(string message, params object[] args)
    {
        Adapter.Info(message, args);
    }

    public static void InfoPart(string forceIDN, string part, string message, params object[] args)
    {
        Adapter.InfoPart(forceIDN, part, message, args);
    }

    public static void Trace(string message, params object[] args)
    {
        Adapter.Trace(message, args);
    }

    public static void TracePart(string forceIDN, string part, string message, params object[] args)
    {
        Adapter.TracePart(forceIDN, part, message, args);
    }

    public static void Warn(string message, params object[] args)
    {
        Adapter.Warn(message, args);
    }

    public static void WarnPart(string forceIDN, string part, string message, params object[] args)
    {
        Adapter.WarnPart(forceIDN, part, message, args);
    }

    public void Write(string message, LoggerLevel level, LoggerType loggerTypes)
    {
        Write(message, level, MessageCategory.GenericMessage, loggerTypes, null, null);
    }

    public void Write(string message, LoggerLevel level, LoggerType loggerTypes, Exception exception)
    {
        Write(message, level, MessageCategory.GenericMessage, loggerTypes, exception, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes)
    {
        Write(message, level, category, loggerTypes, null, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception)
    {
        Write(message, level, category, loggerTypes, exception, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn)
    {
        Write(message, level, category, loggerTypes, exception, forceIdn, null);
    }

    public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn, string partID)
    {
        throw new NotSupportedException();
    }

    public void WriteAll(string message, LoggerLevel level)
    {
        WriteAll(message, level, MessageCategory.GenericMessage, null, null, null);
    }

    public void WriteAll(string message, LoggerLevel level, Exception exception)
    {
        WriteAll(message, level, MessageCategory.GenericMessage, exception, null, null);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category)
    {
        WriteAll(message, level, category, null, null, null);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception)
    {
        WriteAll(message, level, category, exception, null, null);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn)
    {
        WriteAll(message, level, category, exception, forceIdn, null);
    }

    public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn, string partID)
    {
        System.Diagnostics.Debug.WriteLine(message);
    }

    public void WriteAllDebug(string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Debug, MessageCategory.GenericMessage, null, null);
    }

    public void WriteAllDebugPart(string forceIDN, string part, string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Debug, MessageCategory.GenericMessage, null, forceIDN, part);
    }

    public void WriteAllError(Exception exception)
    {
        WriteAll(exception.Message, LoggerLevel.Error, MessageCategory.GenericMessage, exception, null);
    }

    public void WriteAllError(string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Error, MessageCategory.GenericMessage, null, null);
    }

    public void WriteAllError(string message, Exception exception, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Error, MessageCategory.GenericMessage, exception, null);
    }

    public void WriteAllErrorPart(string forceIDN, string part, Exception exception)
    {
        WriteAll(exception.Message, LoggerLevel.Error, MessageCategory.GenericMessage, exception, forceIDN, part);
    }

    public void WriteAllErrorPart(string forceIDN, string part, string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Error, MessageCategory.GenericMessage, null, forceIDN, part);
    }

    public void WriteAllErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Error, MessageCategory.GenericMessage, exception, forceIDN, part);
    }

    public void WriteAllFatal(string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Fatal, MessageCategory.GenericMessage, null, null);
    }

    public void WriteAllFatal(string message, Exception exception, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Fatal, MessageCategory.GenericMessage, exception, null);
    }

    public void WriteAllFatalPart(string forceIDN, string part, string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Fatal, MessageCategory.GenericMessage, null, forceIDN, part);
    }

    public void WriteAllFatalPart(string forceIDN, string part, string message, Exception exception, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Fatal, MessageCategory.GenericMessage, exception, forceIDN, part);
    }

    public void WriteAllInfo(string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Information, MessageCategory.GenericMessage, null, null);
    }

    public void WriteAllInfoPart(string forceIDN, string part, string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Information, MessageCategory.GenericMessage, null, forceIDN, part);
    }

    public void WriteAllTrace(string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Trace, MessageCategory.GenericMessage, null, null);
    }

    public void WriteAllTracePart(string forceIDN, string part, string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Trace, MessageCategory.GenericMessage, null, forceIDN, part);
    }

    public void WriteAllWarn(string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Warning, MessageCategory.GenericMessage, null, null);
    }

    public void WriteAllWarnPart(string forceIDN, string part, string message, params object[] args)
    {
        string message2 = ((args is null || args.Length == 0) ? message : string.Format(message, args));
        WriteAll(message2, LoggerLevel.Warning, MessageCategory.GenericMessage, null, forceIDN, part);
    }
}