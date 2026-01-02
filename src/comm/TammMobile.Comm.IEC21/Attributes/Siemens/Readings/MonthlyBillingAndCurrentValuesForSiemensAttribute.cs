using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Readings;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Siemens.Readings
{
    public class MonthlyBillingAndCurrentValuesForSiemensAttribute : IEC62056MonthlyLoadProfileAttribute
    {
        public MonthlyBillingAndCurrentValuesForSiemensAttribute(DeviceSearchCriteria<DateTime> searchCriteria, ITMDevice device)
            : base(searchCriteria, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonthlyBillingAndCurrentValuesForSiemensAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            string readOutContentWithParity = Value;
            string readOutContent = Value;

            Parameters parameters = new Parameters();

            DeviceParameters deviceParameters = new DeviceParameters { parameters = parameters };

            DateTime dti = DateTime.MinValue;

            IEC62056_Siemens_DataManager dataManager = new IEC62056_Siemens_DataManager(deviceParameters, Costruttore.SIEMENS, dti);

            IEC62056_DataManager.tReadOut readOut = dataManager.GetReadout(readOutContent);


            StrategyRegistryEnhanced anagrafica = new StrategyRegistryEnhanced();
            anagrafica.Registry.DTI = DateTime.MinValue;
            CommandsContainer commands = new CommandsContainer();

            IEC62056_Siemens_Strategy strat = new IEC62056_Siemens_Strategy(null, anagrafica, commands);

            List<IEC62056Strategy.BillingIndex> lBillings_All = strat.GetAvailableBillings(readOut, "Dummy");

            List<IEC62056Strategy.BillingIndex> lBillings = lBillings_All
                                                .Where(t => t.dtRif >= SearchCriteria.From.Value && t.dtRif <= SearchCriteria.To.Value)
                                                .Select(t => t)
                                                .ToList();

            foreach (IEC62056Strategy.BillingIndex item in lBillings)
            {
                List<MeterReading> mr = dataManager.ExtractMeterReadings(item.iBillingID, item.dtRif, readOut);
                if (mr.Count > 0)
                {
                    StrategyResult.Readings.AddRange(mr);
                }
            }

            var currentValues = dataManager.ExtractMeterReadings(-1, DateTime.Now, readOut);
            StrategyResult.Readings.AddRange(currentValues);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
        }
    }
}
