using System;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks;
using Tsm;

namespace Test
{
    public class TestLogger : ILogger
    {
        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log(LogLevel logLevel, Func<string> getMessage)
        {
            Console.WriteLine(getMessage.Invoke());
            //System.Threading.Thread.Sleep(1000);
                
        }

        public void Log(LogLevel logLevel, Exception exception, string format, params object[] args)
        {
            Console.WriteLine(format, args);
            //System.Threading.Thread.Sleep(1000);
        }

        public void Log(Exception exception)
        {
            Console.WriteLine(exception.Message);
            //System.Threading.Thread.Sleep(1000);
        }

        public void Trace(string tag, Func<string> getMessage)
        {
            Console.WriteLine(getMessage.Invoke());
            //System.Threading.Thread.Sleep(1000);
        }
    }
}