using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class TammSharedProperty : TrnProperty
    {
        public const string DeviceSerialNumber = "DeviceSerialNumber";
        public const string RemoteReadingId = "RemoteReadingId";
        public const string FurtherInfo = "FurtherInfo";
        public const string DeviceCommunicationDate = "DeviceCommunicationDate";
        public const string RawCode = "RawCode";
        public const string RawDescription = "RawDescription";
        public const string Timing = "Timing";
        public const string Queue = "Queue";
        public const string EndTime = "EndTime";
        public const string Configurations = "Configurations";
        public const string Day = "Day";
        public const string ProgressiveValue = "ProgressiveValue";
        public const string HesProtocolCode = "HesProtocolCode";
    }
}