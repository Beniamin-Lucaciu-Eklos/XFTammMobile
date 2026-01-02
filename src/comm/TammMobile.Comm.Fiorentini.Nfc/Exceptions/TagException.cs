using System;

namespace TammMobile.Comm.Fiorentini.Nfc.Exceptions
{
    public class TagException : Exception
    {
        public TagException()
        {
        }

        public TagException(string message) : base(message)
        {
        }

        public TagException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
