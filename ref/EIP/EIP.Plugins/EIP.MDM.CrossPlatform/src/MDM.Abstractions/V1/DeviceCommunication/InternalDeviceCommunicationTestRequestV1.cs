using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceCommunicationTestV1
    {
        public InternalDeviceCommunicationTestRequestInfoV1 Info { get; set; }

        public MdmDeviceCommunicationTestSource Source { get; set; }

        public string HesTicket { get; set; }

        public MdmDeviceCommunicationTestStatus Status { get; set; }

        public DateTime CreationDate { get; set; }

        public string CreationOperatorDescription { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class InternalDeviceCommunicationTestRequestInfoV1
    {
        public DeviceCommunicationTestRequestV1 SourceRequest { get; set; }

        public DeviceCommunicationTestOutcomeV1 HesResponse { get; set; }
    }
}
