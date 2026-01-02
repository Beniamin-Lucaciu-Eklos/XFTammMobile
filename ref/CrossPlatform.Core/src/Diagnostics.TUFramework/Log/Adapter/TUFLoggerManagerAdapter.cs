#if NET472
using System;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF
{
    public class TUFLoggerManagerAdapter : ITrnTUFLoggerManagerAdapter
    {
        public ITrnTUFLoggerAdapter GetLogger(LoggerType loggerType)
        {
            return new TUFLoggerAdapter(TUFramework.Logging.LoggerManager.GetInstance().GetLogger((TUFramework.Logging.LoggerType)loggerType));
        }

        public void ChangeInstanceSettings(LoggerType loggerType, bool enabled, LoggerLevel minLevel, LoggerLevel maxLevel)
        {
            TUFramework.Logging.LoggerManager.ChangeInstanceSettings((TUFramework.Logging.LoggerType)loggerType, enabled, (TUFramework.Logging.LoggerLevel)minLevel, (TUFramework.Logging.LoggerLevel)maxLevel);
        }

        public void Debug(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Debug(message, args);
        }

        public void DebugPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.DebugPart(forceIDN, part, message, args);
        }

        public void Error(Exception exception)
        {
            TUFramework.Logging.LoggerManager.Error(exception);
        }

        public void Error(string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Error(message, exception, args);
        }

        public void Error(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Error(message, args);
        }

        public void ErrorPart(string forceIDN, string part, Exception exception)
        {
            TUFramework.Logging.LoggerManager.ErrorPart(forceIDN, part, exception);
        }

        public void ErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.ErrorPart(forceIDN, part, message, exception, args);
        }

        public void ErrorPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.ErrorPart(forceIDN, part, message, args);
        }

        public void Fatal(string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Fatal(message, exception, args);
        }

        public void Fatal(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Fatal(message, args);
        }

        public void FatalPart(string forceIDN, string part, string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.FatalPart(forceIDN, part, message, exception, args);
        }

        public void FatalPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.FatalPart(forceIDN, part, message, args);
        }

        public void Info(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Info(message, args);
        }

        public void InfoPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.InfoPart(forceIDN, part, message, args);
        }

        public void Trace(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Trace(message, args);
        }

        public void TracePart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.TracePart(forceIDN, part, message, args);
        }

        public void Warn(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.Warn(message, args);
        }

        public void WarnPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.WarnPart(forceIDN, part, message, args);
        }

        public void Write(string message, LoggerLevel level, LoggerType loggerTypes)
        {
            TUFramework.Logging.LoggerManager.GetInstance().Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.LoggerType)loggerTypes);
        }

        public void Write(string message, LoggerLevel level, LoggerType loggerTypes, Exception exception)
        {
            TUFramework.Logging.LoggerManager.GetInstance().Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.LoggerType)loggerTypes, exception);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes)
        {
            TUFramework.Logging.LoggerManager.GetInstance().Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, (TUFramework.Logging.LoggerType)loggerTypes);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception)
        {
            TUFramework.Logging.LoggerManager.GetInstance().Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, (TUFramework.Logging.LoggerType)loggerTypes, exception);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn)
        {
            TUFramework.Logging.LoggerManager.GetInstance().Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, (TUFramework.Logging.LoggerType)loggerTypes, exception, forceIdn);
        }

        public void Write(string message, LoggerLevel level, MessageCategory category, LoggerType loggerTypes, Exception exception, string forceIdn, string partID)
        {
            TUFramework.Logging.LoggerManager.GetInstance().Write(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, (TUFramework.Logging.LoggerType)loggerTypes, exception, forceIdn, partID);
        }

        public void WriteAll(string message, LoggerLevel level)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAll(message, (TUFramework.Logging.LoggerLevel)level);
        }

        public void WriteAll(string message, LoggerLevel level, Exception exception)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAll(message, (TUFramework.Logging.LoggerLevel)level, exception);
        }

        public void WriteAll(string message, LoggerLevel level, MessageCategory category)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAll(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category);
        }

        public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAll(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, exception);
        }

        public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAll(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, exception, forceIdn);
        }

        public void WriteAll(string message, LoggerLevel level, MessageCategory category, Exception exception, string forceIdn, string partID)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAll(message, (TUFramework.Logging.LoggerLevel)level, (TUFramework.Logging.MessageCategory)category, exception, forceIdn, partID);
        }

        public void WriteAllDebug(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllDebug(message, args);
        }

        public void WriteAllDebugPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllDebugPart(forceIDN, part, message, args);
        }

        public void WriteAllError(Exception exception)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllError(exception);
        }

        public void WriteAllError(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllError(message, args);
        }

        public void WriteAllError(string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllError(message, exception, args);
        }

        public void WriteAllErrorPart(string forceIDN, string part, Exception exception)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllErrorPart(forceIDN, part, exception);
        }

        public void WriteAllErrorPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllErrorPart(forceIDN, part, message, args);
        }

        public void WriteAllErrorPart(string forceIDN, string part, string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllErrorPart(forceIDN, part, message, exception, args);
        }

        public void WriteAllFatal(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllFatal(message, args);
        }

        public void WriteAllFatal(string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllFatal(message, exception, args);
        }

        public void WriteAllFatalPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllFatalPart(forceIDN, part, message, args);
        }

        public void WriteAllFatalPart(string forceIDN, string part, string message, Exception exception, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllFatalPart(forceIDN, part, message, exception, args);
        }

        public void WriteAllInfo(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllInfo(message, args);
        }

        public void WriteAllInfoPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllInfoPart(forceIDN, part, message, args);
        }

        public void WriteAllTrace(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllTrace(message, args);
        }

        public void WriteAllTracePart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllTracePart(forceIDN, part, message, args);
        }

        public void WriteAllWarn(string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllWarn(message, args);
        }

        public void WriteAllWarnPart(string forceIDN, string part, string message, params object[] args)
        {
            TUFramework.Logging.LoggerManager.GetInstance().WriteAllWarnPart(forceIDN, part, message, args);
        }

        public void Dispose()
        {
            TUFramework.Logging.LoggerManager.GetInstance().Dispose();
        }
    }
}
#endif