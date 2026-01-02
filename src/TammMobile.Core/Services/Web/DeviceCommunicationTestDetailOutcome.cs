using System;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.Services.Web
{
    public class DeviceCommunicationTestDetailOutcome
    {
        public DeviceCommunicationTestDetailOutcome(MdmDeviceCommunicationTestStatus status) 
            : this(status, null) { }

        public DeviceCommunicationTestDetailOutcome(MdmDeviceCommunicationTestStatus status, MdmDeviceCommunicationFailReason? failReason)
        {
            Status = status;
            FailReason = failReason;
        }

        public MdmDeviceCommunicationTestStatus Status { get; protected set; }

        public MdmDeviceCommunicationFailReason? FailReason { get; protected set; }
    }
}
