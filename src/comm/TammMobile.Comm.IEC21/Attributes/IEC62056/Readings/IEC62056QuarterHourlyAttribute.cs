using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.Shared;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Abstractions.Iec;

namespace TammMobile.Comm.IEC21.Attributes.IEC62056.Readings
{
    public abstract class IEC62056QuarterHourlyAttribute : IECHistoricalDataAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS };

        public IEC62056QuarterHourlyAttribute(char commandTypeId, DeviceSearchCriteria<DateTime> searchCriteria, ITMDevice device)
            : base(P01Extensions.IecP01Prefix, BuildRegisterArgument(searchCriteria), commandTypeId, searchCriteria, device, SupportedModelParams)
        {
        }

        private static string BuildRegisterArgument(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            var from = new DateTime(searchCriteria.From.Value.Year, searchCriteria.From.Value.Month, searchCriteria.From.Value.Day, 0, 0, 0);
            var to = new DateTime(searchCriteria.To.Value.Year, searchCriteria.To.Value.Month, searchCriteria.To.Value.Day, 0, 0, 0);

            var p01 = from.BuildIecP01QuarterHoursIntervalRegisterArgument(to);
            return p01;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);
        }

        public override DeviceMeasuresSearchResult GetSearchResult()
        {
            List<DeviceMeasure> measures = StrategyResult.Trace.DailyMeterTracesToDeviceReadings();
            var result = new DeviceMeasuresSearchResult();
            result.Data.AddRange(measures);
            return result;
        }
    }
}
