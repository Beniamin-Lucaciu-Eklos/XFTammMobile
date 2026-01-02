using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using TammMobile.Comm.Shared.Events;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class MetrologicalLogBookAttribute : CtrDeviceField<List<MeterEvent>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        public override List<MeterEvent> Value { get; protected set; }

        public MetrologicalLogBookAttribute(ITMDevice device)
            : base(CtrObj.Eventi, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Table;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            SetValue(value.Events);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            List<DeviceEvent> events = EventsMapper.SacMeterEventToDeviceEvent(Value, Device.Model.HesProtocolCode, MdmDeviceEventQueue.Metrological);

            valuesForReading.Historical.MetrologicalEventsSearchResult.Data.Clear();
            valuesForReading.Historical.MetrologicalEventsSearchResult.Data.AddRange(events);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
        }
    }
}