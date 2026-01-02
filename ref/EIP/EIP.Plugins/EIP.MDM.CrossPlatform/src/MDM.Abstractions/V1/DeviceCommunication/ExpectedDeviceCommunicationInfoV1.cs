using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ExpectedDeviceCommunicationInfoV1
    {
        /// <summary>
        /// yyyyMMdd, used for GME devices that do not have a wake-up time 
        /// </summary>
        public string DayCode { get; set; }

        /// <summary>
        /// Radomisation start interval, see DLMS gas devices
        /// </summary>
        public uint? RandomisationInterval { get; set; }

        /// <summary>
        /// Automatic wake-up time
        /// </summary>
        public TimeSpan? WakeUpTime { get; set; }
    }
}
