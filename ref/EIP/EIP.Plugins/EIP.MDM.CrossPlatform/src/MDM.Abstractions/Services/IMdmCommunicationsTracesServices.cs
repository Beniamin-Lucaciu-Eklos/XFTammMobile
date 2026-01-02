using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmCommunicationsTracesServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        InternalCommunicationsTraceBufferedOutcomeV1 TraceQueueSentMessage(bool outcome, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem, DateTime? timestamp, string connectionKey, string queueName, string address, string xmlMessage);

        InternalCommunicationsTraceBufferedOutcomeV1 TraceRequestQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem);

        InternalCommunicationsTraceBufferedOutcomeV1 TraceResponseQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem);

        InternalCommunicationsTraceBufferedOutcomeV1 TracePublishQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem);

        InternalCommunicationsTraceBufferedOutcomeV1 TraceQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem, MdmCommunicationsTraceCommunicationTypeForQueueTechnology communicationType);

        InternalCommunicationsTraceBufferedOutcomeV1 TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem? externalSystem, bool outcome, string errorMessage, MdmCommunicationsTraceContentType contentType, string url, string methodName, string companyId, string rawRequest, string rawResponse);
    }
}
