//using System;
//using Terranova.CrossPlatform.Core.Diagnostics;
//using Tsm;
//using Xamarin.Essentials;

//namespace Terranova.CrossPlatform.Core.Tests.Log;

////TMBL Logger Tsm Listener
//public class TsmLogListener : ILogger
//{
//    private static readonly string DevicePlatform = DeviceInfo.Platform.ToString();
//    private static readonly bool IsiOS = DevicePlatform == "iOS";

//    public virtual bool IsEnabled(LogLevel logLevel)
//    {
//        return true;
//    }

//    public virtual void Trace(string tag, Func<string> getMessage)
//    {
//        Log(LogLevel.Trace, () => $"[{tag}] - {getMessage()}");
//    }

//    public virtual void Log(LogLevel logLevel, Func<string> getMessage)
//    {
//        Log(logLevel, null, getMessage());
//    }

//    public virtual void Log(Exception exception)
//    {
//        Log(LogLevel.Error, exception, null);
//    }

//    public virtual void Log(LogLevel logLevel, Exception exception, string format, params object[] args)
//    {
//        if (exception is not null)
//        {
//            Console.WriteLine(exception.Message);
//        }
//        else
//        {
//            Console.WriteLine(format, args);
//        }

//        if (IsiOS)
//        {
//            if (format?.StartsWith("Central manager new state", StringComparison.InvariantCultureIgnoreCase) ?? false)
//            {
//                System.Threading.Thread.Sleep(2000);
//            }

//            if (format?.StartsWith("CommDevicesWatcher: starting discovery", StringComparison.InvariantCultureIgnoreCase) ?? false)
//            {
//                System.Threading.Thread.Sleep(2000);
//            }

//            if (format?.StartsWith("Manager scan for peripherals", StringComparison.InvariantCultureIgnoreCase) ?? false)
//            {
//                System.Threading.Thread.Sleep(2000);
//            }
//        }

//        if (Logger is null)
//            return;

//        switch (logLevel)
//        {
//            case LogLevel.Debug:
//            case LogLevel.Trace:
//                if (exception is not null)
//                {
//                    Logger.WriteTrace(exception, b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                else
//                {
//                    Logger.WriteTrace(b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                break;

//            case LogLevel.Information:
//                if (exception is not null)
//                {
//                    Logger.WriteInfo(exception, b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                else
//                {
//                    Logger.WriteInfo(b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                break;

//            case LogLevel.Warning:
//                if (exception is not null)
//                {
//                    Logger.WriteWarning(exception, b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                else
//                {
//                    Logger.WriteWarning(b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                break;

//            case LogLevel.Error:
//                if (exception is not null)
//                {
//                    Logger.WriteError(exception, b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                else
//                {
//                    Logger.WriteError(b => b.AddFormat(format, args).AddTag(TMLogTag.DeviceIO));
//                }
//                break;

//            default:
//                break;
//        }
//    }

//    public static ITrnLogger Logger { get; set; }
//}
