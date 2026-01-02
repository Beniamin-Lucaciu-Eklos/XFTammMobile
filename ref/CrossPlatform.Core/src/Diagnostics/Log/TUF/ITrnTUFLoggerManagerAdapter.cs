using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF;

[Flags]
public enum LoggerType
{
    None = 0x0,
    Mail = 0x1,
    Database = 0x2,
    TextFile = 0x4,
    EventLog = 0x8,
    RemoteLog = 0x10
}

public enum LoggerLevel
{
    Trace,
    Debug,
    Information,
    Warning,
    Error,
    Fatal
}

public enum MessageCategory
{
    GenericMessage,
    GenericError,
    Database,
    PageError,
    Input,
    Security,
    Mail,
    Navigation,
    Configuration,
    Form,
    AddIn,
    Execution
}

public interface ITrnTUFLoggerManagerAdapter : IDisposable
{
    ITrnTUFLoggerAdapter GetLogger(LoggerType loggerType);

    void ChangeInstanceSettings(LoggerType loggerType, bool enabled, LoggerLevel minLevel, LoggerLevel maxLevel);

    void Debug(string message, params object[] args);
    void DebugPart(string forceIDN, string part, string message, params object[] args);
    void Error(Exception exception);
    void Error(string message, Exception exception, params object[] args);
    void Error(string message, params object[] args);
    void ErrorPart(string forceIDN, string part, Exception exception);
    void ErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args);
    void ErrorPart(string forceIDN, string part, string message, params object[] args);
    void Fatal(string message, Exception exception, params object[] args);
    void Fatal(string message, params object[] args);
    void FatalPart(string forceIDN, string part, string message, Exception exception, params object[] args);
    void FatalPart(string forceIDN, string part, string message, params object[] args);
    void Info(string message, params object[] args);
    void InfoPart(string forceIDN, string part, string message, params object[] args);
    void Trace(string message, params object[] args);
    void TracePart(string forceIDN, string part, string message, params object[] args);
    void Warn(string message, params object[] args);
    void WarnPart(string forceIDN, string part, string message, params object[] args);

    void Write(string message, LoggerLevel level, LoggerType loggerTypes);
    void Write(string message, LoggerLevel level, LoggerType loggerTypes, Exception exception);
    void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes);
    void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception);
    void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn);
    void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn, string partID);
    void WriteAll(string message, LoggerLevel level);
    void WriteAll(string message, LoggerLevel level, Exception exception);
    void WriteAll(string message, LoggerLevel level, MessageCategory category);
    void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception);
    void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn);
    void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn, string partID);
    void WriteAllDebug(string message, params object[] args);
    void WriteAllDebugPart(string forceIDN, string part, string message, params object[] args);
    void WriteAllError(Exception exception);
    void WriteAllError(string message, params object[] args);
    void WriteAllError(string message, Exception exception, params object[] args);
    void WriteAllErrorPart(string forceIDN, string part, Exception exception);
    void WriteAllErrorPart(string forceIDN, string part, string message, params object[] args);
    void WriteAllErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args);
    void WriteAllFatal(string message, params object[] args);
    void WriteAllFatal(string message, Exception exception, params object[] args);
    void WriteAllFatalPart(string forceIDN, string part, string message, params object[] args);
    void WriteAllFatalPart(string forceIDN, string part, string message, Exception exception, params object[] args);
    void WriteAllInfo(string message, params object[] args);
    void WriteAllInfoPart(string forceIDN, string part, string message, params object[] args);
    void WriteAllTrace(string message, params object[] args);
    void WriteAllTracePart(string forceIDN, string part, string message, params object[] args);
    void WriteAllWarn(string message, params object[] args);
    void WriteAllWarnPart(string forceIDN, string part, string message, params object[] args);
}