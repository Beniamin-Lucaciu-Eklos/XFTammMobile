using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types.Historical.Events.ItronCorus;
using TammMobile.Comm.Shared;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.DailyLoadProfile;

public class DailyLoadProfileCaptureObjectsForItronCorusAttribute
                : DailyLoadProfileCaptureObjectsAttribute
{
    protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
    protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS };

    private readonly DeviceSearchCriteria<DateTime> _searchCriteria;
    private readonly DeviceMeasuresSearchResult _searchResult;

    public DailyLoadProfileCaptureObjectsForItronCorusAttribute(ITMDevice device, DeviceSearchCriteria<DateTime> searchCriteria)
        : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
    {
        _searchCriteria = searchCriteria;
        TSMSelector = BuildSelector(searchCriteria);
        _searchResult = new DeviceMeasuresSearchResult();
    }

    public static DeviceFieldInfo CreateInfo()
    {
        return new DeviceFieldInfo(typeof(DailyLoadProfileCaptureObjectsForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
    }

    protected override void OnAcquireValue(object value)
    {
        DlmsData[] dlmsDataArray = (DlmsData[])value;

        if (dlmsDataArray is not null)
        {
            try
            {
                DlmsReceivedData dlmsData = DlmsConversions.CreateDlmsReceivedData(DlmsDataType.Array, dlmsDataArray);

                var dataManager = new DlmsItronDataManagerTnv();

                DlmsRequestData rd = new DlmsRequestData(DlmsObjectId.Dbase_Day);

                string sacFromDateWithCurrentCulture = _searchCriteria.From.Value.ToString();
                string sacToDateWithCurrentCulture = _searchCriteria.To.Value.ToString();

                rd.AddParameter(DlmsDataType.VisibleString, sacFromDateWithCurrentCulture);
                rd.AddParameter(DlmsDataType.VisibleString, sacToDateWithCurrentCulture);

                DlmsPostProcessUnitTnv dp = new DlmsPostProcessUnitTnv(rd, dlmsData);

                TMSacStrategyResult sr = new TMSacStrategyResult();

                dataManager.ElementsForPostProcess.Add(dp);

                dataManager.ProcessDati(sr, new DeviceParameters());

                List<DeviceMeasure> readings = sr.Readings.DailyMeterReadingsToDeviceMeasures();

                _searchResult.Data.AddRange(readings);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }
    }

    private static DlmsSelectiveAccessDescriptor BuildSelector(DeviceSearchCriteria<DateTime> searchCriteria)
    {
        const int selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

        DlmsData unixTimeDef = new DlmsStruct(new DlmsData[]{
                                        new DlmsUnsigned(1),
                                        new DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                        new DlmsInteger((sbyte)2),
                                        new DlmsUnsigned(0) });

        DlmsData parameter = new DlmsStruct(new DlmsData[]{
                                        unixTimeDef,
                                        new DlmsDoubleLongUnsigned(searchCriteria.From.Value.ToUnixSeconds()),
                                        new DlmsDoubleLongUnsigned(searchCriteria.To.Value.ToUnixSeconds()),
                                        new DlmsArray() });

        return new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
    }

    //private static DlmsSelectiveAccessDescriptor BuildSelector(DeviceSearchCriteria<DateTime> searchCriteria)
    //{
    //    DateTime from = searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value;
    //    DateTime to = searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value;
    //    var descriptor = DLMSHelper.GetDateTimeSelectiveAccessDescriptor(from, to);
    //    return descriptor;
    //}

    protected override DeviceMeasuresSearchResult BuildResult() => _searchResult;

}