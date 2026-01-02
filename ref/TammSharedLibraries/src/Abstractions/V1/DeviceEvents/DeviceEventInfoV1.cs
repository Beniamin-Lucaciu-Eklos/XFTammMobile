using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions.V1.DeviceEvents
{
    /// <summary>
    /// Content about Device event
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DeviceEventInfoV1 : ITrnDto, ITrnAcquireService<DeviceEventInfoV1>, ITrnCloneService<DeviceEventInfoV1>
    {
        /// <summary>
        /// Hes Protocol Code
        /// </summary>
        [TrnMap(TammSharedProperty.HesProtocolCode)]
        public string HesProtocolCode { get; set; }

        /// <summary>
        /// Tamm event value, see <see cref="MdmDeviceEvent"/> for managed values 
        /// </summary>
        [TrnMap(TammSharedProperty.Value)]
        public MdmDeviceEvent? Value { get; set; }

        /// <summary>
        /// Raw event code (received from device manufacturer)
        /// </summary>
        [TrnMap(TammSharedProperty.RawCode)]
        public string RawCode { get; set; }

        /// <summary>
        /// Raw event description (received from device manufacturer)
        /// </summary>
        [TrnMap(TammSharedProperty.RawDescription)]
        public string RawDescription { get; set; }

        /// <summary>
        /// (Event) timing, see <see cref="MdmDeviceEventTiming"/> for managed values
        /// </summary>
        [TrnMap(TammSharedProperty.Timing)]
        public MdmDeviceEventTiming? Timing { get; set; }

        /// <summary>
        /// (Event) queue, see <see cref="MdmDeviceEventQueue"/> for managed values
        /// </summary>
        [TrnMap(TammSharedProperty.Queue)]
        public MdmDeviceEventQueue? Queue { get; set; }

        /// <summary>
        /// (Event) progressive value
        /// </summary>
        [TrnMap(TammSharedProperty.ProgressiveValue)]
        public long? ProgressiveValue { get; set; }

        internal string ResourceKeyPrefix { get; set; }

        public virtual DeviceEventInfoV1 Acquire(DeviceEventInfoV1 other)
        {
            if (other is not null && other != this)
            {
                HesProtocolCode = other.HesProtocolCode;
                Queue = other.Queue;
                RawCode = other.RawCode;
                RawDescription = other.RawDescription;
                Timing = other.Timing;
                Value = other.Value;
                ProgressiveValue = other.ProgressiveValue;
                ResourceKeyPrefix = other.ResourceKeyPrefix;
            }

            return this;
        }

        public virtual DeviceEventInfoV1 Clone()
        {
            var eventInfo = new DeviceEventInfoV1();

            eventInfo.Acquire(this);

            return eventInfo;
        }
    }
}