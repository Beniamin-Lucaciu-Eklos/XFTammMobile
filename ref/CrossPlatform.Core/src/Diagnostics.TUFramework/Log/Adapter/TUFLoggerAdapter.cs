#if NET472
using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF
{
    public class TUFLoggerAdapter : ITrnTUFLoggerAdapter
    {
        private readonly TUFramework.Logging.Logger _underlyingLogger;

        public TUFLoggerAdapter(TUFramework.Logging.Logger underlyingLogger)
        {
            _underlyingLogger = underlyingLogger;
        }

        public bool Enabled => _underlyingLogger.Enabled;

        public LoggerType LoggerType => (LoggerType)_underlyingLogger.LoggerType;

        public LoggerLevel MaxLoggerLevel => (LoggerLevel)_underlyingLogger.MaxLoggerLevel;

        public LoggerLevel MaxTempLoggerLevel => (LoggerLevel)_underlyingLogger.MinTempLoggerLevel;

        public LoggerLevel MinLoggerLevel => (LoggerLevel)_underlyingLogger.MinLoggerLevel;

        public LoggerLevel MinTempLoggerLevel => (LoggerLevel)_underlyingLogger.MinTempLoggerLevel;

        public void Write(string message, LoggerLevel level)
        {
            _underlyingLogger.Write(message, (TUFramework.Logging.LoggerLevel)level);
        }

        public void Write(string message, LoggerLevel level, Exception exception)
        {
            _underlyingLogger.Write(message, (TUFramework.Logging.LoggerLevel)level, exception);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category)
        {
            _underlyingLogger.Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category, Exception exception)
        {
            _underlyingLogger.Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, exception);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn)
        {
            _underlyingLogger.Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, exception, forceIdn);
        }

        public void Dispose()
        {
            _underlyingLogger.Dispose();
        }
    }
}
#endif