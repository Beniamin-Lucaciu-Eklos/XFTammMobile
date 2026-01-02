using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.Shared;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Abstractions.Iec;

namespace TammMobile.Comm.IEC21.Attributes.Siemens.Readings
{
    public class QuarterHourlyForSiemensAttribute : IECHistoricalDataAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS };

        public QuarterHourlyForSiemensAttribute(ITMDevice device, DeviceSearchCriteria<DateTime> searchCriteria)
            : base(P01Extensions.IecP01Prefix, BuildRegisterArgument(searchCriteria), '6', searchCriteria, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(QuarterHourlyForSiemensAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        private static string BuildRegisterArgument(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            int minutes = 15;

            var from = new DateTime(searchCriteria.From.Value.Year, searchCriteria.From.Value.Month, searchCriteria.From.Value.Day, 0, minutes, 0);
            var to = new DateTime(searchCriteria.To.Value.Year, searchCriteria.To.Value.Month, searchCriteria.To.Value.Day, 0, 0, 0);

            var p01 = from.BuildIecP01QuarterHoursIntervalRegisterArgument(to);
            return p01;
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            try
            {
                DeviceParameters parameters = new DeviceParameters();

                parameters.MeasureAcquired(OutType.EP_15, SearchCriteria.From.Value);
                IEC62056_Siemens_DataManager dataManager = new IEC62056_Siemens_DataManager(parameters, Costruttore.SIEMENS, DateTime.MinValue);

                string answer = value[0];

                answer = answer.Replace("\n", string.Empty);
                answer = answer.Replace("\t", string.Empty);
                answer = answer.Replace("\r", string.Empty);
                answer = answer.Replace(" ", string.Empty);
                string from = string.Format("{0:yyMMdd}0000", SearchCriteria.From.Value);

                dataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(dataManager.COMMAND_DBASE15.Address, from, answer));

                dataManager.ProcessElements(StrategyResult);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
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
