using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Reading
{
    public class MonthlyLoadProfileCaptureObjectsForIskraMT880Attribute : LoadProfileCaptureObjectsAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS };

        protected List<EnergyLoadProfileGmeCaptureObject> CaptureObjectsList;

        private readonly IDeviceValues _valuesForWriting;
        private readonly DeviceMeasuresSearchResult _searchResult;


        public MonthlyLoadProfileCaptureObjectsForIskraMT880Attribute(ITMDevice device, IDeviceValues valuesForWriting)
            : base(new byte[] { 0, 0, 98, 1, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjectsList = new List<EnergyLoadProfileGmeCaptureObject>();
            _valuesForWriting = valuesForWriting;

            _searchResult = new DeviceMeasuresSearchResult();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonthlyLoadProfileCaptureObjectsForIskraMT880Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsDataArray = (DlmsData[])value;

            if (dlmsDataArray is not null)
            {
                foreach (var dlms in dlmsDataArray)
                {
                    try
                    {
                        DlmsData[] SingleBilling = new DlmsData[] { dlms };
                        DlmsReceivedData dlmsData = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, SingleBilling);

                        StrategyRegistryEnhanced anagrafica = new StrategyRegistryEnhanced();
                        anagrafica.Registry.DTI = DateTime.MinValue;
                        anagrafica.Registry.TMZ = (byte)TimeZoneHelper.Zone.West_Europe_Standard_Time;
                        CommandsContainer commands = new CommandsContainer();

                        DlmsGsmIskraStrategyTnv _strat = new DlmsGsmIskraStrategyTnv(null, anagrafica, commands);
                        _strat.SetScaler
                        (
                            _valuesForWriting.DemandActiveEnergyImportScaler.Value,
                            _valuesForWriting.TotalActiveEnergyImportScaler.Value,
                            _valuesForWriting.MaxActiveEnergyImportScaler.Value
                        );

                        List<MeterReading> _reading = _strat.ExtractValues(dlmsData);
                        DeviceMeasuresSearchResult _result = Value.BillingPeriodMeterReadingsToDeviceReadingsSearchResult(Device.Model.DefaultScaler, _reading.ToArray(), Device.Logger);
                        _searchResult.Data.AddRange(_result.Data);

                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        throw;
                    }
                }
            }
        }

        protected override DeviceMeasuresSearchResult BuildResult() => _searchResult;
    }
}
