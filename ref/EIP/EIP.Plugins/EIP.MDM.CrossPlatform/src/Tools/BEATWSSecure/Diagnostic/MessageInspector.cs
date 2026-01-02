using System;
using System.ServiceModel.Dispatcher;
using Terranova.CrossPlatform.Core.Abstractions;

namespace BEATWSSecure.Diagnostic
{
    public class MessageInpector : IClientMessageInspector
    {
        public void AfterReceiveReply(ref System.ServiceModel.Channels.Message reply, object correlationState)
        {
            BEATWSSecureApplication.Current.Logger.WriteDebug($"Received SOAP reply:{Environment.NewLine}{reply.ToString()}");
            return;
        }

        public object BeforeSendRequest(ref System.ServiceModel.Channels.Message request, System.ServiceModel.IClientChannel channel)
        {
            BEATWSSecureApplication.Current.Logger.WriteDebug($"Sent SOAP request:{Environment.NewLine}{request.ToString()}");
            return null;
        }
    }
}
