using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Reading
{
    public class MonthlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute : LoadProfileCaptureObjectsBaseForLandisAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_BILLING_PERIOD_TOTALIZERS_DOWNLOAD_RECORDS };

        protected List<EnergyLoadProfileGmeCaptureObject> CaptureObjectsList;

        private readonly IDeviceValues _valuesForWriting;
        private readonly DeviceMeasuresSearchResult _searchResult;

        public MonthlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute(ITMDevice device, IDeviceValues valuesForWriting)
            //DlmsObjectId.Dbase_Billing_Period_Schema1_L
            : base(new byte[] { 0, 0, 98, 1, 0, 126 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjectsList = new List<EnergyLoadProfileGmeCaptureObject>();
            _valuesForWriting = valuesForWriting;
            _searchResult = new DeviceMeasuresSearchResult();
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

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonthlyLoadProfileCaptureObjectsForLandisGyrZMDAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsDataArray = (DlmsData[])value;

            if (dlmsDataArray is not null)
            {
                try
                {
                    DlmsReceivedData dlmsData = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, dlmsDataArray);

                    DlmsLandisGyrDataManagerTnv dataManager = new DlmsLandisGyrDataManagerTnv(DateTime.Now);
                    dataManager.SetScaler
                    (
                        _valuesForWriting.DemandActiveEnergyImportScaler.Value,
                        _valuesForWriting.TotalActiveEnergyImportScaler.Value,
                        _valuesForWriting.MaxActiveEnergyImportScaler.Value
                    );

                    DlmsRequestData rd = new DlmsRequestData(DlmsObjectId.Dbase_Billing_Period_Schema1_L);

                    DlmsPostProcessUnitTnv dp = new DlmsPostProcessUnitTnv(rd, dlmsData);

                    TMSacStrategyResult sr = new TMSacStrategyResult();

                    dataManager.ElementsForPostProcess.Add(dp);

                    dataManager.ProcessDati(sr, new DeviceParameters());

                    DeviceMeasuresSearchResult _result = Value.BillingPeriodMeterReadingsToDeviceReadingsSearchResult(Device.Model.DefaultScaler, sr.Readings.ToArray(), Device.Logger);
                    _searchResult.Data.AddRange(_result.Data);

                }
                catch (Exception ex)
                {
                    _ = ex;
                    throw;
                }
            }
        }

        protected override DeviceMeasuresSearchResult BuildResult() => _searchResult;


    }
}
