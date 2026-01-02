using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Ctr.Attributes.Base.Readings;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class TraceThAttribute : CtrHistoricalDataAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.TEMPERATURE_TRACE_DOWNLOAD_RECORDS };

        public TraceThAttribute(ITMDevice device)
            : base(CtrObj.T_h, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.TraceC;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TraceThAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            DeviceMeasuresSearchResult result = new DeviceMeasuresSearchResult();

            List<MeterTrace> traces = value.Trace;

            if (traces is not null)
            {
                try
                {
                    List<DeviceMeasure> measures = traces.MapToHourlyTracesForItaly(value.Readings);
                    result.Data.AddRange(measures);
                }
                catch (Exception ex)
                {
                    _ = ex;
                    throw;
                }
            }

            SetValue(result);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Historical.HourlyTemperatureTracesSearchResult.Data.Clear();
            valuesForReading.Historical.HourlyTemperatureTracesSearchResult.Data.AddRange(Value.Data);
        }
    }
}
