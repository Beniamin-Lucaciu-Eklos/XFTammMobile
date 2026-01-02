using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading
{
    public class QuarterHourlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute : LoadProfileCaptureObjectsBaseForLandisAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_TRACE_DOWNLOAD_RECORDS };

        private readonly IDeviceValues _valuesForWriting;
        private readonly DeviceSearchCriteria<DateTime> _searchCriteria;
        private readonly DeviceMeasuresSearchResult _searchResult;

        //TMBL [GME_CODE_REVIEW]
        public QuarterHourlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute(ITMDevice device, IDeviceValues valuesForWriting, DeviceSearchCriteria<DateTime> searchCriteria)
            //DlmsObjectId.LoadProfileRecordingPeriod1
            : base(new byte[] { 1, 0, 99, 1, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _valuesForWriting = valuesForWriting;
            _searchCriteria = searchCriteria;
            TSMSelector = BuildSelector(searchCriteria);
            _searchResult = new DeviceMeasuresSearchResult();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(QuarterHourlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsDataArray = (DlmsData[])value;

            if (dlmsDataArray is not null)
            {
                try
                {
                    DlmsReceivedData dlmsData = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, dlmsDataArray);

                    DlmsLandisGyrDataManagerTnv dataManager = new DlmsLandisGyrDataManagerTnv(DateTime.MinValue);
                    dataManager.SetScaler
                    (
                        _valuesForWriting.DemandActiveEnergyImportScaler.Value,
                        _valuesForWriting.TotalActiveEnergyImportScaler.Value,
                        _valuesForWriting.MaxActiveEnergyImportScaler.Value
                    );

                    DlmsRequestData rd = new DlmsRequestData(DlmsObjectId.LoadProfileRecordingPeriod1);

                    string sacFromDateWithCurrentCulture = _searchCriteria.From.Value.ToString();
                    string sacToDateWithCurrentCulture = _searchCriteria.To.Value.ToString();

                    rd.AddParameter(DlmsDataType.VisibleString, sacFromDateWithCurrentCulture);
                    rd.AddParameter(DlmsDataType.VisibleString, sacToDateWithCurrentCulture);

                    DlmsPostProcessUnitTnv dp = new DlmsPostProcessUnitTnv(rd, dlmsData);

                    TMSacStrategyResult sr = new TMSacStrategyResult();

                    dataManager.ElementsForPostProcess.Add(dp);

                    dataManager.ProcessDati(sr, new DeviceParameters());

                    List<DeviceMeasure> traces = sr.Trace.DailyMeterTracesToDeviceReadings();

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
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsData fromValue = GMEHelper.BuildClockOctetString(searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value);
            DlmsData toValue = GMEHelper.BuildClockOctetString(searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value);

            DlmsData parameter = new DlmsStruct(new DlmsData[] { GMEHelper.ClockTypedValueForLandisSelectiveAccess, fromValue, toValue, new DlmsArray() });

            var descriptor = new DlmsSelectiveAccessDescriptor(selector, parameter);
            return descriptor;
        }

        protected override DeviceMeasuresSearchResult BuildResult() => _searchResult;
    }
}
