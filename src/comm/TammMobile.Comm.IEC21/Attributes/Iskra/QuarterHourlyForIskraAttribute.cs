using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Readings;
using TammMobile.Core.Devices;
using Terranova.Tamm.Protocols.Abstractions.Iec;

namespace TammMobile.Comm.IEC21.Attributes.Iskra
{
    public class QuarterHourlyForIskraAttribute : IEC62056QuarterHourlyAttribute
    {
        public QuarterHourlyForIskraAttribute(ITMDevice device, DeviceSearchCriteria<DateTime> searchCriteria)
            : base('5', searchCriteria, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(QuarterHourlyForIskraAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            DeviceParameters parameters = new DeviceParameters();

            parameters.MeasureAcquired(OutType.EP_15, SearchCriteria.From.Value);
            IEC62056_Iskra_DataManager dataManager = new IEC62056_Iskra_DataManager(parameters, Costruttore.ISKRA_IEC62056, DateTime.MinValue);

            string answer = value[0].IecP01Normalize();
            string from = string.Format("{0:yyMMdd}0000", SearchCriteria.From.Value);

            dataManager.ElementsForPostProcess.Add(new IEC62056PostProcessDbUnit(dataManager.COMMAND_DBASE15.Address, from, answer));

            dataManager.ProcessElements(StrategyResult);
        }
    }
}
