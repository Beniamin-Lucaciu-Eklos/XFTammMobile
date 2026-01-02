using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF;

public interface ITrnTUFLoggerAdapter : IDisposable
{
    bool Enabled { get; }
    LoggerType LoggerType { get; }
    LoggerLevel MaxLoggerLevel { get; }
    LoggerLevel MaxTempLoggerLevel { get; }
    LoggerLevel MinLoggerLevel { get; }
    LoggerLevel MinTempLoggerLevel { get; }

    void Write(string message, LoggerLevel level);
    void Write(string message, LoggerLevel level, Exception exception);
    void Write(string message, LoggerLevel level, MessageCategory category);
    void Write(string message, LoggerLevel level, MessageCategory category, Exception exception);
    void Write(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn);
}
