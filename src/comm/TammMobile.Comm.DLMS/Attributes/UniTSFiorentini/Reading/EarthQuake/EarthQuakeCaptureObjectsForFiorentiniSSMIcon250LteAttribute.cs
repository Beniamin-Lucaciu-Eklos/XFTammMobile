using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helper;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Shared.Events;
using TammMobile.Comm.Shared.Helpers;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.EarthQuake
{
    public class EarthQuakeCaptureObjectsForFiorentiniSSMIcon250LteAttribute : EventsCaptureObjectsAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.EARTHQUAKE_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE };

        private readonly IDeviceValues _valuesForWriting;
        private readonly DeviceSearchCriteria<ushort> _searchCriteria;
        private readonly DeviceEventsSearchResult _searchResult;

        public EarthQuakeCaptureObjectsForFiorentiniSSMIcon250LteAttribute(ITMDevice device, IDeviceValues valuesForWriting, DeviceSearchCriteria<ushort> searchCriteria)
            : base(new byte[] { 7, 0, 99, 98, 128, 7 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _valuesForWriting = valuesForWriting;
            _searchCriteria = searchCriteria;
            TSMSelector = BuildSelector(searchCriteria);
            _searchResult = new DeviceEventsSearchResult();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EarthQuakeCaptureObjectsForFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
                    var sacEvents = dataManager.EventLogsImmediateExtract(DlmsObjectId.EventLogEarthQuakeSsm, dlmsData, nameof(EarthQuakeCaptureObjectsForFiorentiniSSMIcon250LteAttribute));

                    List<DeviceEvent> events = EventsMapper.SacMeterEventToDeviceEvent(sacEvents, Device.Model.HesProtocolCode, MdmDeviceEventQueue.Earthquake);

                    _searchResult.Data.AddRange(events);
                }
                catch (Exception ex)
                {
                    _ = ex;
                    throw;
                }
            }
        }

        private DlmsSelectiveAccessDescriptor BuildSelector(DeviceSearchCriteria<ushort> searchCriteria)
        {
            //TMBL [CR_EMANUELE] sostituire uint.MaxValue con il dato del modello
            ushort from = searchCriteria.From is not null ? searchCriteria.From.Value : (ushort)0;
            ushort to = searchCriteria.To is null ? searchCriteria.To.Value : ushort.MaxValue;
            var descriptor = DLMSHelper.GetIndexSelectiveAccessDescriptor(DlmsObjectId.Event_Counter_for_EarthQuake_log, from, to);
            return descriptor;
        }

        protected override DeviceEventsSearchResult BuildResult() => _searchResult;
    }
}
