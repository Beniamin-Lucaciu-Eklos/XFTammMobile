using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class DeviceCommunicationTestOutcomeV1
    {
        public DateTime? RequestSentDate;

        public string RequestRawContent;

        public string ResponseRawContent;

        public string ResponseTicket;
    }
}
