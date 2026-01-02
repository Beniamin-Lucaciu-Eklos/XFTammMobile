using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public sealed class TrnLoggerStub : TrnLoggerBase
    {
        protected override string OnWriteTrace(string message)
        {
            Console.WriteLine(message);
            LastMessage = message;
            OnLogMessage?.Invoke(message);
            return message;
        }

        protected override string OnWriteDebug(string message)
        {
            Console.WriteLine(message);
            LastMessage = message;
            OnLogMessage?.Invoke(message);
            return message;
        }

        protected override string OnWriteInfo(string message)
        {
            Console.WriteLine(message);
            LastMessage = message;
            OnLogMessage?.Invoke(message);
            return message;
        }

        protected override string OnWriteWarning(string message)
        {
            Console.WriteLine(message);
            LastMessage = message;
            OnLogMessage?.Invoke(message);
            return message;
        }

        protected override string OnWriteError(string message)
        {
            Console.WriteLine(message);
            LastMessage = message;
            OnLogMessage?.Invoke(message);
            return message;
        }

        public string LastMessage { get; private set; }
    }
}
