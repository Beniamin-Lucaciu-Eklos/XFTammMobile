using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading
{
    public class MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute : LoadProfileCaptureObjectForActarisAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS };

        protected List<EnergyLoadProfileGmeCaptureObject> CaptureObjectsList;

        private readonly IDeviceValues _valuesForWriting;
        private readonly DeviceMeasuresSearchResult _searchResult;

        public MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute(ITMDevice device, IDeviceValues valuesForWriting)
            : base(new byte[] { 0, 1, 98, 1, 0, 101 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjectsList = new List<EnergyLoadProfileGmeCaptureObject>();
            _valuesForWriting = valuesForWriting;

            _searchResult = new DeviceMeasuresSearchResult();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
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

                        DlmsGsmActarisStrategyTnv _strat = new DlmsGsmActarisStrategyTnv(null, anagrafica, commands);
                        _strat.SetScaler
                        (
                            _valuesForWriting.DemandActiveEnergyImportScaler.Value,
                            0,
                            0
                        );

                        DlmsValueAndType octetStringBillingDate = dlmsData.dlmsValueAndType.GetValueByInstanceID("0100628601FF", DlmsDataType.OctetString);
                        DateTime billingDate = DlmsDataManagerTnv.CosemOctetStringToDateTime((byte[])octetStringBillingDate.value);

                        List<MeterReading> readings = _strat.ExtractValues(dlmsData.dlmsValueAndType, false, billingDate);

                        _strat.LoggedMeasure.AddRange(CreateMaximumDemand(_valuesForWriting));


                        if (_strat.IsMaximumDemandProgrammed())
                        {
                            // Extract Max Import
                            MeterReading mr = _strat.ExtractMaxValuePF(dlmsData.dlmsValueAndType, _strat.LoggedMeasure.Where(t => t.IsProgrammed && t.OutType_PF == OutType.PiccoPotAtt_pf).ToList(), billingDate);
                            if (mr != null)
                                readings.Add(mr);

                            //Extract Max Export
                            mr = _strat.ExtractMaxValuePF(dlmsData.dlmsValueAndType, _strat.LoggedMeasure.Where(t => t.IsProgrammed && t.OutType_PF == OutType.PiccoPotAttExp_pf).ToList(), billingDate);
                            if (mr != null)
                                readings.Add(mr);
                        }

                        DeviceMeasuresSearchResult _result = Value.BillingPeriodMeterReadingsToDeviceReadingsSearchResult(Device.Model.DefaultScaler, readings.ToArray(), Device.Logger);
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

        protected List<DlmsGsmActarisStrategyTnv.MaximumDemandTnv> CreateMaximumDemand(IDeviceValues ValuesForWriting)
        {
            List<DlmsGsmActarisStrategyTnv.MaximumDemandTnv> result = new List<DlmsGsmActarisStrategyTnv.MaximumDemandTnv>();

            var LoggedMaxDemand1 = ValuesForWriting.LoggedMaxDemand1.Value;
            var LoggedMaxDemand2 = ValuesForWriting.LoggedMaxDemand2.Value;
            var LoggedMaxDemand3 = ValuesForWriting.LoggedMaxDemand3.Value;
            var LoggedMaxDemand4 = ValuesForWriting.LoggedMaxDemand4.Value;
            var LoggedMaxDemand5 = ValuesForWriting.LoggedMaxDemand5.Value;
            var LoggedMaxDemand6 = ValuesForWriting.LoggedMaxDemand6.Value;

            result.Add(new DlmsGsmActarisStrategyTnv.MaximumDemandTnv((DlmsObjectId)LoggedMaxDemand1.Item1, (DlmsObjectId?)LoggedMaxDemand1.Item2));
            result.Add(new DlmsGsmActarisStrategyTnv.MaximumDemandTnv((DlmsObjectId)LoggedMaxDemand2.Item1, (DlmsObjectId?)LoggedMaxDemand2.Item2));
            result.Add(new DlmsGsmActarisStrategyTnv.MaximumDemandTnv((DlmsObjectId)LoggedMaxDemand3.Item1, (DlmsObjectId?)LoggedMaxDemand3.Item2));
            result.Add(new DlmsGsmActarisStrategyTnv.MaximumDemandTnv((DlmsObjectId)LoggedMaxDemand4.Item1, (DlmsObjectId?)LoggedMaxDemand4.Item2));
            result.Add(new DlmsGsmActarisStrategyTnv.MaximumDemandTnv((DlmsObjectId)LoggedMaxDemand5.Item1, (DlmsObjectId?)LoggedMaxDemand5.Item2));
            result.Add(new DlmsGsmActarisStrategyTnv.MaximumDemandTnv((DlmsObjectId)LoggedMaxDemand6.Item1, (DlmsObjectId?)LoggedMaxDemand6.Item2));

            return result;

        }

        protected override DeviceMeasuresSearchResult BuildResult() => _searchResult;
    }
}
