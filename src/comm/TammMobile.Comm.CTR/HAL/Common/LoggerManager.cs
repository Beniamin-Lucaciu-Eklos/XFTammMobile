using System;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public enum LoggerLevel
    {
        Trace = 0,
        Debug = 1,
        Information = 2,
        Warning = 3,
        Error = 4,
        Fatal = 5
    }

    [Flags]
    public enum LoggerTypes
    {
        None = 0,
        Mail = 1,
        Database = 2,
        TextFile = 4,
        EventLog = 8
    }

    public class LoggerManager
    {
        private static LoggerManager _instance;

        public static LoggerManager GetInstance()
        {
            if (_instance == null)
                _instance = new LoggerManager();
            return _instance;
        }

        public static void Info(string message, params object[] args)
        {
            System.Diagnostics.Debug.Print("Information:" + message, args);
        }

        public static void Warn(string message, params object[] args)
        {
            System.Diagnostics.Debug.Print("Warning:" + message, args);
        }

        public static void Error(string message, params object[] args)
        {
            System.Diagnostics.Debug.Print("Error:" + message, args);
        }

        public static void Error(Exception ex)
        {
            System.Diagnostics.Debug.Print("Error:" + ex.ToString());
        }

        public static void Debug(string message, params object[] args)
        {
            System.Diagnostics.Debug.Print("Debug:" + message, args);
        }

        public void Write(string message, LoggerLevel level, LoggerTypes loggerTypes)
        {
            System.Diagnostics.Debug.Write(string.Format("{0}: {1}", level, message), loggerTypes.ToString());
        }

        public void Write(string message, LoggerLevel level, LoggerTypes loggerTypes, Exception exception)
        {
            System.Diagnostics.Debug.Write(string.Format("{0}: {1}\n{2}", level, message, exception.ToString()), loggerTypes.ToString());
        }
    }
}
