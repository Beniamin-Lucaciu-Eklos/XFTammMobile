using Terranova.CrossPlatform.Core.Abstractions.Messaging;

namespace Terranova.CrossPlatform.Mobile.Core.Messaging
{
    public class TrnBindingContextChangeMessage : TrnMessage
    {
        public static string Code => nameof(TrnBindingContextChangeMessage);

        public TrnBindingContextChangeMessage()
        {
        }

        public override string GetCode()
        {
            return Code;
        }
    }
}