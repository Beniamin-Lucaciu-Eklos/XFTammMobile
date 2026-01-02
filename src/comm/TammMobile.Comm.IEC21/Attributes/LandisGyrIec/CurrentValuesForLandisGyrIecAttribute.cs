using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Readings;
using TammMobile.Comm.Shared;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.LandisGyrIec
{
    public class CurrentValuesForLandisGyrIecAttribute : IEC62056MonthlyLoadProfileAttribute
    {
        public CurrentValuesForLandisGyrIecAttribute(DeviceSearchCriteria<DateTime> searchCriteria, ITMDevice device)
            : base(searchCriteria, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentValuesForLandisGyrIecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            string readOutContentWithParity = Value;
            string readOutContent = Value;

            Parameters parameters = new Parameters();

            DeviceParameters deviceParameters = new DeviceParameters { parameters = parameters };

            DateTime dti = DateTime.MinValue;

            IEC62056_LandisGyr_DataManager dataManager = new IEC62056_LandisGyr_DataManager(deviceParameters, Costruttore.LANDISGYR_IEC62056, dti);

            IEC62056_DataManager.tReadOut readOut = dataManager.GetReadout(readOutContent);

            StrategyRegistryEnhanced anagrafica = new StrategyRegistryEnhanced();
            anagrafica.Registry.DTI = DateTime.MinValue;
            CommandsContainer commands = new CommandsContainer();

            IEC62056_LandisGyr_Strategy strategy = new IEC62056_LandisGyr_Strategy(null, anagrafica, commands);

            var currentValues = dataManager.ExtractMeterReadings(-1, DateTime.Now, readOut);
            StrategyResult.Readings.AddRange(currentValues);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ReadingsMapper.CollectValue(valuesForReading, StrategyResult.Readings);
        }
    }
}
