using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared;
using TammMobile.Comm.Shared.Helpers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.HourlyLoadProfile
{
    public class HourlyLoadProfileCaptureObjectsForFiorentiniSSMIcon250LteAttribute : LoadProfileCaptureObjectsAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS };

        private readonly IDeviceValues _valuesForWriting;
        private readonly DeviceSearchCriteria<DateTime> _searchCriteria;
        private readonly DeviceMeasuresSearchResult _searchResult;

        public HourlyLoadProfileCaptureObjectsForFiorentiniSSMIcon250LteAttribute(ITMDevice device, IDeviceValues valuesForWriting, DeviceSearchCriteria<DateTime> searchCriteria)
            : base(new byte[] { 7, 0, 99, 98, 128, 9 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _valuesForWriting = valuesForWriting;
            _searchCriteria = searchCriteria;
            TSMSelector = BuildSelector(searchCriteria);
            _searchResult = new DeviceMeasuresSearchResult();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileCaptureObjectsForFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsDataArray = (DlmsData[])value;

            if (dlmsDataArray is not null)
            {
                try
                {
                    //TMBL [CR_EMANUELE] Per l'ora giorno gas da passare al SAC, provare a utilizzare
                    //StartOfConventionalGasDayForUniTSAttribute con l'ope GAS_G
                    // Per il TimeZone: provare a utilizzare ClockTimeZoneForUniTSAttribute 
                    //TMBL [CR_EMANUELE]: verificare che Device.NonMetrologicalFirmwareVersion.Value sia nel formato atteso
                    // da VersionHelper
                    var deviceFirmwareVersion = DeviceFirmwareVersionFactory.Create(Device.NonMetrologicalFirmwareVersion.Value, Device.Model.Kind.GetCostruttoreHesProtocolCodeOrDefault().Value);
                    var sacZone = SacHelper.KnownTimeZoneValueToSacZone(Device.TimeZone.Value.Value);

                    DlmsReceivedData dlmsData = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, dlmsDataArray);
                    DlmsUniTspp4SamgasSsmDataManagerTnv dataManager = new DlmsUniTspp4SamgasSsmDataManagerTnv(TimeSpan.FromMinutes(0), sacZone, deviceFirmwareVersion, true, null);

                    DlmsRequestData rd = new DlmsRequestData(DlmsObjectId.Dbase_Hour_FiorentiniSSM);

                    string sacFromDateWithCurrentCulture = _searchCriteria.From.Value.ToString();
                    string sacToDateWithCurrentCulture = _searchCriteria.To.Value.ToString();

                    rd.AddParameter(DlmsDataType.VisibleString, sacFromDateWithCurrentCulture);
                    rd.AddParameter(DlmsDataType.VisibleString, sacToDateWithCurrentCulture);

                    DlmsPostProcessUnitTnv dp = new DlmsPostProcessUnitTnv(rd, dlmsData);

                    TMSacStrategyResult sr = new TMSacStrategyResult();

                    dataManager.ElementsForPostProcess.Add(dp);

                    dataManager.ProcessDati(sr, new DeviceParameters());

                    List<DeviceMeasure> traces = sr.Trace.DailyMeterTracesToDeviceReadings();

                    //TMBL [CR_EMANUELE]: aggiungere a DailyMeterTracesToDeviceReadings Pressione e Temperatura

                    _searchResult.Data.AddRange(traces);

                }
                catch (Exception ex)
                {
                    _ = ex;
                    throw;
                }
            }
        }

        private DlmsSelectiveAccessDescriptor BuildSelector(DeviceSearchCriteria<DateTime> searchCriteria)
        {
            DateTime from = searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value;
            DateTime to = searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value;
            var descriptor = DLMSHelper.GetDateTimeSelectiveAccessDescriptor(from, to);
            return descriptor;
        }

        protected override DeviceMeasuresSearchResult BuildResult() => _searchResult;
    }
}
