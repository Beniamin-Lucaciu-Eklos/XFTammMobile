using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

namespace Terranova.CrossPlatform.Core.Web
{
    public class TrnWCFInspectBehavior : IEndpointBehavior
    {
        /// <summary>
        /// AddBindingParameters
        /// </summary>
        /// <param name="endpoint">service endpoint</param>
        /// <param name="bindingParameters">bindingParameters</param>
        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
        {
        }

        /// <summary>
        /// ApplyClientBehavior method adds ClientInspector property to the collection of clientRuntime messageInspectors
        /// </summary>
        /// <param name="endpoint">service endpoint</param>
        /// <param name="clientRuntime">clientRuntime</param>
        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            clientRuntime.MessageInspectors.Add(ClientInspector);
        }

        /// <summary>
        /// ApplyDispatchBehavior
        /// </summary>
        /// <param name="endpoint">endpoint</param>
        /// <param name="endpointDispatcher">endpointDispatcher</param>
        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
        {
        }

        /// <summary>
        /// Validate method
        /// </summary>
        /// <param name="endpoint">endpoint</param>
        public void Validate(ServiceEndpoint endpoint)
        {
        }

        /// <summary>
        /// ClientInspector
        /// </summary>
        public TrnWCFClientMessageInspector ClientInspector { get; } = new TrnWCFClientMessageInspector();
    }

    public class TrnWCFClientMessageInspector : IClientMessageInspector
    {
        /// <summary>
        /// BeforeSendRequest
        /// </summary>
        /// <param name="request">request</param>
        /// <param name="channel">channel</param>
        /// <returns>null</returns>
        public object BeforeSendRequest(ref System.ServiceModel.Channels.Message request, IClientChannel channel)
        {
            OnBeforeSendRequest?.Invoke($"{request}");
            return null;
        }

        /// <summary>
        /// AfterReceiveReply
        /// </summary>
        /// <param name="reply">reply</param>
        /// <param name="correlationState">correlationState</param>
        public void AfterReceiveReply(ref System.ServiceModel.Channels.Message reply, object correlationState)
        {
            OnAfterReceiveReply?.Invoke($"{reply}");
        }

        /// <summary>
        /// OnBeforeSendRequest
        /// </summary>
        public Action<string> OnBeforeSendRequest { get; set; }

        /// <summary>
        /// OnAfterReceiveReply 
        /// </summary>
        public Action<string> OnAfterReceiveReply { get; set; }
    }
}