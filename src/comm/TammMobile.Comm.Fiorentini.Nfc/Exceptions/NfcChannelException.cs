using System;

namespace TammMobile.Comm.Fiorentini.Nfc.Exceptions
{
    public class NfcChannelException : Exception
    {
        public NfcChannelException()
        {
        }

        public NfcChannelException(string message) : base(message)
        {
        }

        public NfcChannelException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
