using System;
using System.Runtime.Serialization;

namespace SACObjects.Abstractions
{
    public enum RequestFailReason
    {
        UnknownRecipient = 1,
        SecurityViolation,
        UnknownCommand,
        MissingParameter,
        OutOfRangeParameter,
        UnavailableForRecipient,
        StoringFailure,
        GenericException,
        InvalidParameter,
        ExistingCommand,
        TemporaryFailure
    }

    [Serializable]
    public sealed class CommandRequestException : Exception
    {
        public readonly RequestFailReason ErrorCode;
        public CommandRequestException(string message) : base(message)
        {
            ErrorCode = RequestFailReason.GenericException;
        }

        public CommandRequestException(RequestFailReason code, string message) : base(message)
        {
            ErrorCode = code;
        }

        private CommandRequestException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
