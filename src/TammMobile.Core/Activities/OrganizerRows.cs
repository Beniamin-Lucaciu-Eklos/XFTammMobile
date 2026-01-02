using DBEnum;
using System;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Activities
{
    [Serializable()]
    public class OrganizerRows : IOrganizerRows
    {
        public OrganizerRows()
        {
            Initialize();
        }

        private void Initialize()
        {
            TimeZone = new ValueInfo<KnownTimeZoneValue?>(null, nameof(TimeZone));
            AutoDst = new ValueInfo<AutoDSTValue?>(null, nameof(AutoDst));

            StartOfConventionalGasDay = new ValueInfo<TimeSpan?>(null, nameof(StartOfConventionalGasDay));

            AwakeningTime1 = new ValueInfo<TimeSpan?>(null, nameof(AwakeningTime1));
            AwakeningTime2 = new ValueInfo<TimeSpan?>(null, nameof(AwakeningTime2));
            AwakeningTime3 = new ValueInfo<TimeSpan?>(null, nameof(AwakeningTime3));
            AwakeningTime4 = new ValueInfo<TimeSpan?>(null, nameof(AwakeningTime4));
            WakeUpDuration = new ValueInfo<int?>(null, nameof(WakeUpDuration));
            WakeUpRandomInterval = new ValueInfo<TimeSpan?>(null, nameof(WakeUpRandomInterval));

            SimPin = new ValueInfo<string>(null, nameof(SimPin));
            Iccid = new ValueInfo<string>(null, nameof(Iccid));
            SimTelephoneNumber = new ValueInfo<string>(null, nameof(SimTelephoneNumber));
            IsSimOnChip = new ValueInfo<bool?>(null, nameof(IsSimOnChip));

            PLMN = new ValueInfo<uint?>(null, nameof(PLMN));

            PMInstMode = new ValueInfo<string>(null, nameof(PMInstMode));
            Apn = new ValueInfo<string>(null, nameof(Apn));
            ApnUsn = new ValueInfo<string>(null, nameof(ApnUsn));
            ApnPwd = new ValueInfo<string>(null, nameof(ApnPwd));

            NBIoTMode = new ValueInfo<NBIoTMode>(null, nameof(NBIoTMode));
            CurrentPairingCommunicationModule = new ValueInfo<PairingCommunicationModuleReading>(null, nameof(CurrentPairingCommunicationModule));

            SacIp = new ValueInfo<string>(null, nameof(SacIp));
            SacPort = new ValueInfo<string>(null, nameof(SacPort));

            ValveEnablePin = new ValueInfo<string>(null, nameof(ValveEnablePin));

            RemoteClient1 = new ValueInfo<RemoteClient>(null, nameof(RemoteClient1));
            RemoteClient2 = new ValueInfo<RemoteClient>(null, nameof(RemoteClient2));
            RemoteClient3 = new ValueInfo<RemoteClient>(null, nameof(RemoteClient3));
            RemoteClient4 = new ValueInfo<RemoteClient>(null, nameof(RemoteClient4));

            PhysicalChannelInformationPlan = new ValueInfo<PhysicalChannelInformationPlan>(null, nameof(PhysicalChannelInformationPlan));
            RFChannel = new ValueInfo<PhysicalChannel?>(null, nameof(RFChannel));
            PM1RFMode = new ValueInfo<bool?>(null, nameof(PM1RFMode));
            PM1IsAffiliated = new ValueInfo<bool?>(null, nameof(PM1IsAffiliated)); 
            FileName = new ValueInfo<string>(null, nameof(FileName));
            SACCommunicationEnabled = new ValueInfo<bool?>(null, nameof(SACCommunicationEnabled));

            ValveMustBeClosedWhenCommAbsenceForAConfigurableTime = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenCommAbsenceForAConfigurableTime));
            ValveNumberOfDaysWithoutCommsThreshold = new ValueInfo<ushort?>(null, nameof(ValveNumberOfDaysWithoutCommsThreshold));
            ValveMustBeClosedWhenTamperingAttemptsAboveThreshold = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenTamperingAttemptsAboveThreshold));
            ValveMustBeClosedWhenCriticalBatteryLevel = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenCriticalBatteryLevel));
            ValveMustBeClosedWhenUnauthorizedBatteryChange = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenUnauthorizedBatteryChange));
            ValveMustBeClosedWhenTooLongBatteryChange = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenTooLongBatteryChange));
            ValveMustBeClosedWhenMeasuringSystemFault = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenMeasuringSystemFault));
            ValveCannotBeClosedOnSpecialDays = new ValueInfo<bool?>(null, nameof(ValveCannotBeClosedOnSpecialDays));
            ValvePINNeededForOpening = new ValueInfo<bool?>(null, nameof(ValvePINNeededForOpening));
            ValveMandatoryTestOnLossInOpening = new ValueInfo<bool?>(null, nameof(ValveMandatoryTestOnLossInOpening));
            

            ValveMustBeClosedWhenEnableLeakageTestAndFail = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenEnableLeakageTestAndFail));
            ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute));
            ValveMustBeClosedWhenPressureIsOutOfRange = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenPressureIsOutOfRange));
            ValveMustBeClosedWhenGasTemperatureIsOutOfRange = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenGasTemperatureIsOutOfRange));
            ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange));
            ValveMustBeClosedWhenAirDetectedIntoGasPipe = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenAirDetectedIntoGasPipe));
            ValveMustBeClosedWhenEarthquakeIsDetected = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenEarthquakeIsDetected));
            ValveMustBeClosedWhenBackflowEvent = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenBackflowEvent));
            ValveMustBeClosedWhenBatteryLowEvent = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenBatteryLowEvent));
            ValveMustBeClosedWhenOverflowEvent = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenOverflowEvent));
            ValveMustBeClosedWhenTamperingEvent = new ValueInfo<bool?>(null, nameof(ValveMustBeClosedWhenTamperingEvent));

            StartSensorErrorNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartSensorErrorNotificationAlarm));
            StopSensorErrorNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopSensorErrorNotificationAlarm));
            StartInverseFlowDetectedAlarm = new ValueInfo<bool?>(null, nameof(StartInverseFlowDetectedAlarm));
            StopInverseFlowDetectedAlarm = new ValueInfo<bool?>(null, nameof(StopInverseFlowDetectedAlarm));
            StartFlowrateOverflowDetectedAlarm = new ValueInfo<bool?>(null, nameof(StartFlowrateOverflowDetectedAlarm));
            StopFlowrateOverflowDetectedAlarm = new ValueInfo<bool?>(null, nameof(StopFlowrateOverflowDetectedAlarm));
            StartFlowrateOverloadDetectedAlarm = new ValueInfo<bool?>(null, nameof(StartFlowrateOverloadDetectedAlarm));
            StopFlowrateOverloadDetectedAlarm = new ValueInfo<bool?>(null, nameof(StopFlowrateOverloadDetectedAlarm));
            StartTamperingEventDetectedAlarm = new ValueInfo<bool?>(null, nameof(StartTamperingEventDetectedAlarm));
            StopTamperingEventDetectedAlarm = new ValueInfo<bool?>(null, nameof(StopTamperingEventDetectedAlarm));
            StartLowBatteryNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartLowBatteryNotificationAlarm));
            StopLowBatteryNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopLowBatteryNotificationAlarm));
            StartCriticalBatteryLevelNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartCriticalBatteryLevelNotificationAlarm));
            StopCriticalBatteryLevelNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopCriticalBatteryLevelNotificationAlarm));
            StartOutOfRangeTemperatureNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartOutOfRangeTemperatureNotificationAlarm));
            StopOutOfRangeTemperatureNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopOutOfRangeTemperatureNotificationAlarm));
            StartTemperatureReadNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartTemperatureReadNotificationAlarm));
            StopTemperatureReadNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopTemperatureReadNotificationAlarm));
            StartAirDetectionNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartAirDetectionNotificationAlarm));
            StopAirDetectionNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopAirDetectionNotificationAlarm));
            FirmwareIntegrityErrorNotificationAlarm = new ValueInfo<bool?>(null, nameof(FirmwareIntegrityErrorNotificationAlarm));
            StartOutOfRangePressureNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartOutOfRangePressureNotificationAlarm));
            StopOutOfRangePressureNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopOutOfRangePressureNotificationAlarm));
            EarthquakeNotificationAlarm = new ValueInfo<bool?>(null, nameof(EarthquakeNotificationAlarm));
            ValveClosedAlarmNotificationAlarm = new ValueInfo<bool?>(null, nameof(ValveClosedAlarmNotificationAlarm));
            StartOutOfRangeIntermediatePressureNotificationAlarm = new ValueInfo<bool?>(null, nameof(StartOutOfRangeIntermediatePressureNotificationAlarm));
            StopOutOfRangeIntermediatePressureNotificationAlarm = new ValueInfo<bool?>(null, nameof(StopOutOfRangeIntermediatePressureNotificationAlarm));
            FirmwareResetNotificationAlarm = new ValueInfo<bool?>(null, nameof(FirmwareResetNotificationAlarm));

            SetCommunicationBandCatMLte01 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte01));
            SetCommunicationBandCatMLte02 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte02));
            SetCommunicationBandCatMLte03 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte03));
            SetCommunicationBandCatMLte04 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte04));
            SetCommunicationBandCatMLte05 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte05));
            SetCommunicationBandCatMLte08 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte08));
            SetCommunicationBandCatMLte12 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte12));
            SetCommunicationBandCatMLte13 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte13));
            SetCommunicationBandCatMLte18 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte18));
            SetCommunicationBandCatMLte19 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte19));
            SetCommunicationBandCatMLte20 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte20));
            SetCommunicationBandCatMLte25 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte25));
            SetCommunicationBandCatMLte26 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte26));
            SetCommunicationBandCatMLte27 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte27));
            SetCommunicationBandCatMLte28 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte28));
            SetCommunicationBandCatMLte31 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte31));
            SetCommunicationBandCatMLte66 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte66));
            SetCommunicationBandCatMLte72 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte72));
            SetCommunicationBandCatMLte73 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte73));
            SetCommunicationBandCatMLte85 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandCatMLte85));

            SetCommunicationBandNBIoTLte01 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte01));
            SetCommunicationBandNBIoTLte02 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte02));
            SetCommunicationBandNBIoTLte03 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte03));
            SetCommunicationBandNBIoTLte04 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte04));
            SetCommunicationBandNBIoTLte05 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte05));
            SetCommunicationBandNBIoTLte08 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte08));
            SetCommunicationBandNBIoTLte12 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte12));
            SetCommunicationBandNBIoTLte13 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte13));
            SetCommunicationBandNBIoTLte18 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte18));
            SetCommunicationBandNBIoTLte19 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte19));
            SetCommunicationBandNBIoTLte20 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte20));
            SetCommunicationBandNBIoTLte25 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte25));
            SetCommunicationBandNBIoTLte28 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte28));
            SetCommunicationBandNBIoTLte31 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte31));
            SetCommunicationBandNBIoTLte66 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte66));
            SetCommunicationBandNBIoTLte71 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte71));
            SetCommunicationBandNBIoTLte72 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte72));
            SetCommunicationBandNBIoTLte73 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte73));
            SetCommunicationBandNBIoTLte85 = new ValueInfo<bool?>(null, nameof(SetCommunicationBandNBIoTLte85));

            LeakageTestDuration = new ValueInfo<ushort?>(null, nameof(LeakageTestDuration));
            LeakageGasFlow = new ValueInfo<ushort?>(null, nameof(LeakageGasFlow));

            FirmwareKDL = new ValueInfo<string>(null, nameof(FirmwareKDL));
            FirmwareHashTag = new ValueInfo<string>(null, nameof(FirmwareHashTag));
            KeyC = new ValueInfo<string>(null, nameof(KeyC));

            PushFrequency1 = new ValueInfo<TimeSpan?>(null, nameof(PushFrequency1));
            PushFrequency2 = new ValueInfo<TimeSpan?>(null, nameof(PushFrequency2));
        }

        [IdentityColumn()]
        [Load(true)]
        public long IDT { set; get; }

        [Load(true)]
        public long KID { set; get; }

        [Load(true)]
        public string IDN { get; set; }

        public string ActivityCodeDescription { get { return TammMobile.Resources.ResourcesHelper.GetLocalizedDBDescription(Code); } }

        [Load(true)]
        public DeviceActivityCode Code { set; get; }

        [Load(true)]
        protected string PMINSTMODE
        {
            get { return PMInstMode.Value; }
            set { PMInstMode.SetValue(value); }
        }

        public IValueInfo<string> PMInstMode { get; private set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? SDATE { set; get; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? EDATE { set; get; }

        [Load(true)]
        public string CESI { set; get; }

        [Load(true)]
        public ActivityOutcome? EsitoID { get; set; }

        [Load(true)]
        [TrnMaxLength(255)]
        public string Note { set; get; }

        [Load(true)]
        public string KPR { set; get; }

        [Load(true)]
        protected KnownTimeZoneValue? TZONE
        {
            get { return TimeZone.Value; }
            set { TimeZone.SetValue(value); }
        }

        public IValueInfo<KnownTimeZoneValue?> TimeZone { get; private set; }

        [Load(true)]
        protected AutoDSTValue? AUTODST
        {
            get { return AutoDst.Value; }
            set { AutoDst.SetValue(value); }
        }

        public IValueInfo<AutoDSTValue?> AutoDst { get; private set; }

        [Load(true)]
        protected string GHOD
        {
            get { return StartOfConventionalGasDay.Value.TryPackTimeHHmm(); }
            set { StartOfConventionalGasDay.SetValue(value.TryUnPackTimeHHmm()); }
        }

        [TrnMaxLength(4)]
        public IValueInfo<TimeSpan?> StartOfConventionalGasDay { get; private set; }

        [Load(true)]
        [TrnMaxLength(4)]
        protected string WUTT
        {
            get { return AwakeningTime1.Value.TryPackTimeHHmm(); }
            set { AwakeningTime1.SetValue(value.TryUnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime1 { get; private set; }

        [Load(true)]
        [TrnMaxLength(4)]
        protected string WUTT2
        {
            get { return AwakeningTime2.Value.TryPackTimeHHmm(); }
            set { AwakeningTime2.SetValue(value.TryUnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime2 { get; private set; }

        [Load(true)]
        [TrnMaxLength(4)]
        protected string WUTT3
        {
            get { return AwakeningTime3.Value.TryPackTimeHHmm(); }
            set { AwakeningTime3.SetValue(value.TryUnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime3 { get; private set; }

        [Load(true)]
        [TrnMaxLength(4)]
        protected string WUTT4
        {
            get { return AwakeningTime4.Value.TryPackTimeHHmm(); }
            set { AwakeningTime4.SetValue(value.TryUnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> AwakeningTime4 { get; private set; }

        public IValueInfo<int?> WakeUpDuration { get; private set; }

        [Load(true)]
        [TrnMaxLength(4)]
        protected string WUTTRI
        {
            get { return WakeUpRandomInterval.Value.TryPackTimeHHmm(); }
            set { WakeUpRandomInterval.SetValue(value.TryUnPackTimeHHmm()); }
        }

        public IValueInfo<TimeSpan?> WakeUpRandomInterval { get; private set; }

        [Load(true)]
        protected string PIN
        {
            get { return SimPin.Value; }
            set { SimPin.SetValue(value); }
        }

        public IValueInfo<bool?> IsSimOnChip { get; private set; }

        [TrnMaxLength(4)]
        public IValueInfo<string> SimPin { get; private set; }

        [TrnMaxLength(20)]
        public IValueInfo<string> Iccid { get; private set; }

        public IValueInfo<string> SimTelephoneNumber { get; private set; }

        [TrnMaxLength(6)]
        public IValueInfo<uint?> PLMN { get; private set; }

        [Load(true)]
        protected string APN
        {
            get { return Apn.Value; }
            set { Apn.SetValue(value); }
        }

        [TrnMaxLength(100)]
        public IValueInfo<string> Apn { get; private set; }

        [Load(true)]
        protected string APNUSN
        {
            get { return ApnUsn.Value; }
            set { ApnUsn.SetValue(value); }
        }

        [TrnMaxLength(100)]
        public IValueInfo<string> ApnUsn { get; private set; }

        [Load(true)]
        protected string APNPWD
        {
            get { return ApnPwd.Value; }
            set { ApnPwd.SetValue(value); }
        }

        [TrnMaxLength(100)]
        public IValueInfo<string> ApnPwd { get; private set; }

        [Load(true)]
        protected string SACIP
        {
            get { return SacIp.Value; }
            set { SacIp.SetValue(value); }
        }

        [TrnMaxLength(15)]
        public IValueInfo<string> SacIp { get; private set; }

        [Load(true)]
        protected string SACPORT
        {
            get { return SacPort.Value; }
            set { SacPort.SetValue(value); }
        }

        [TrnMaxLength(10)]
        public IValueInfo<string> SacPort { get; private set; }

        public IValueInfo<RemoteClient> RemoteClient1 { get; set; }
        public IValueInfo<RemoteClient> RemoteClient2 { get; set; }
        public IValueInfo<RemoteClient> RemoteClient3 { get; set; }
        public IValueInfo<RemoteClient> RemoteClient4 { get; set; }

        public IValueInfo<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; private set; }
        public IValueInfo<PhysicalChannel?> RFChannel { get; private set; }
        public IValueInfo<bool?> PM1RFMode { get; private set; }
        public IValueInfo<bool?> PM1IsAffiliated { get; private set; }
        

        [Column("FLN")]
        protected string FLN
        {
            get { return FileName.Value; }
            set { FileName.SetValue(value); }
        }

        public IValueInfo<string> FileName { get; private set; }

        [Load(true)]
        public string VF { get; set; }

        [Load(true)]
        public string PREPR { get; set; }

        public IValueInfo<bool?> SACCommunicationEnabled { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; set; }

        public IValueInfo<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenCriticalBatteryLevel { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenTooLongBatteryChange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenMeasuringSystemFault { get; private set; }

        public IValueInfo<bool?> ValveCannotBeClosedOnSpecialDays { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenEnableLeakageTestAndFail { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenPressureIsOutOfRange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenGasTemperatureIsOutOfRange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenAirDetectedIntoGasPipe { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenEarthquakeIsDetected { get; private set; }

        public IValueInfo<bool?> ValvePINNeededForOpening { get; private set; }

        public IValueInfo<string> ValveEnablePin { get; private set; }

        public IValueInfo<bool?> ValveMandatoryTestOnLossInOpening { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenBackflowEvent { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenBatteryLowEvent { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenOverflowEvent { get; private set; }

        public IValueInfo<bool?> ValveMustBeClosedWhenTamperingEvent { get; private set; }

        public bool? ValveOutputState { get; set; }
        
        public IValueInfo<bool?> StartSensorErrorNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopSensorErrorNotificationAlarm { get; private set; }
        
        public IValueInfo<bool?> StartInverseFlowDetectedAlarm { get; private set; }
        
        public IValueInfo<bool?> StopInverseFlowDetectedAlarm { get; private set; }

        public IValueInfo<bool?> StartFlowrateOverflowDetectedAlarm { get; private set; }

        public IValueInfo<bool?> StopFlowrateOverflowDetectedAlarm { get; private set; }

        public IValueInfo<bool?> StartFlowrateOverloadDetectedAlarm { get; private set; }

        public IValueInfo<bool?> StopFlowrateOverloadDetectedAlarm { get; private set; }

        public IValueInfo<bool?> StartTamperingEventDetectedAlarm { get; private set; }

        public IValueInfo<bool?> StopTamperingEventDetectedAlarm { get; private set; }
        
        public IValueInfo<bool?> StartLowBatteryNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopLowBatteryNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StartCriticalBatteryLevelNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopCriticalBatteryLevelNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StartOutOfRangeTemperatureNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopOutOfRangeTemperatureNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StartTemperatureReadNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopTemperatureReadNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StartAirDetectionNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopAirDetectionNotificationAlarm { get; private set; }

        public IValueInfo<bool?> FirmwareIntegrityErrorNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StartOutOfRangePressureNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopOutOfRangePressureNotificationAlarm { get; private set; }

        public IValueInfo<bool?> EarthquakeNotificationAlarm { get; private set; }

        public IValueInfo<bool?> ValveClosedAlarmNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StartOutOfRangeIntermediatePressureNotificationAlarm { get; private set; }

        public IValueInfo<bool?> StopOutOfRangeIntermediatePressureNotificationAlarm { get; private set; }

        public IValueInfo<bool?> FirmwareResetNotificationAlarm { get; private set; }


        public IValueInfo<bool?> SetCommunicationBandCatMLte01 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte02 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte03 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte04 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte05 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte08 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte12 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte13 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte18 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte19 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte20 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte25 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte26 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte27 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte28 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte31 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte66 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte72 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte73 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandCatMLte85 { get; private set; }


        public IValueInfo<bool?> SetCommunicationBandNBIoTLte01 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte02 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte03 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte04 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte05 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte08 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte12 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte13 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte18 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte19 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte20 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte25 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte28 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte31 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte66 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte71 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte72 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte73 { get; private set; }

        public IValueInfo<bool?> SetCommunicationBandNBIoTLte85 { get; private set; }


        public IValueInfo<ushort?> LeakageTestDuration { get; private set; }

        public IValueInfo<ushort?> LeakageGasFlow { get; private set; }

        public IValueInfo<string> FirmwareKDL { get; private set; }

        public IValueInfo<string> FirmwareHashTag { get; private set; }

        public IValueInfo<string> KeyC { get; private set; }

        public IValueInfo<TimeSpan?> PushFrequency1 { get; private set; }
        public IValueInfo<TimeSpan?> PushFrequency2 { get; private set; }

        public IValueInfo<NBIoTMode> NBIoTMode { get; private set; }
        public IValueInfo<PairingCommunicationModuleReading> CurrentPairingCommunicationModule { get; private set; }

        public enum DSTValue
        {
            [DBValue("0")]
            OraSolare,
            [DBValue("1")]
            OraLegale
        }

        public IOrganizerRows Acquire(IOrganizerRows other)
        {
            if (other is not null && other != this)
            {
                IDT = other.IDT;
                KID = other.KID;
                IDN = other.IDN;
                Code = other.Code;
                PMInstMode.Acquire(other.PMInstMode);
                SDATE = other.SDATE;
                EDATE = other.EDATE;
                CESI = other.CESI;
                EsitoID = other.EsitoID;
                Note = other.Note;
                KPR = other.KPR;
                TimeZone.Acquire(other.TimeZone);
                AutoDst.Acquire(other.AutoDst);
                StartOfConventionalGasDay.Acquire(other.StartOfConventionalGasDay);
                AwakeningTime1.Acquire(other.AwakeningTime1);
                AwakeningTime2.Acquire(other.AwakeningTime2);
                AwakeningTime3.Acquire(other.AwakeningTime3);
                AwakeningTime4.Acquire(other.AwakeningTime4);
                WakeUpDuration.Acquire(other.WakeUpDuration);
                WakeUpRandomInterval.Acquire(other.WakeUpRandomInterval);
                SimPin.Acquire(other.SimPin);
                Iccid.Acquire(other.Iccid);
                SimTelephoneNumber.Acquire(other.SimTelephoneNumber);
                Apn.Acquire(other.Apn);
                ApnUsn.Acquire(other.ApnUsn);
                ApnPwd.Acquire(other.ApnPwd);
                SacIp.Acquire(other.SacIp);
                SacPort.Acquire(other.SacPort);
                RemoteClient1.Acquire(other.RemoteClient1);
                RemoteClient2.Acquire(other.RemoteClient2);
                RemoteClient3.Acquire(other.RemoteClient3);
                RemoteClient4.Acquire(other.RemoteClient4);
                PhysicalChannelInformationPlan.Acquire(other.PhysicalChannelInformationPlan);
                RFChannel.Acquire(other.RFChannel);
                PM1RFMode = other.PM1RFMode;
                PM1IsAffiliated = other.PM1IsAffiliated;
                FileName.Acquire(other.FileName);
                VF = other.VF;
                PREPR = other.PREPR;
                SACCommunicationEnabled.Acquire(other.SACCommunicationEnabled);

                ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Acquire(other.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime);
                ValveNumberOfDaysWithoutCommsThreshold.Acquire(other.ValveNumberOfDaysWithoutCommsThreshold);
                ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Acquire(other.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold);
                ValveMustBeClosedWhenCriticalBatteryLevel.Acquire(other.ValveMustBeClosedWhenCriticalBatteryLevel);
                ValveMustBeClosedWhenUnauthorizedBatteryChange.Acquire(other.ValveMustBeClosedWhenUnauthorizedBatteryChange);
                ValveMustBeClosedWhenTooLongBatteryChange.Acquire(other.ValveMustBeClosedWhenTooLongBatteryChange);
                ValveMustBeClosedWhenMeasuringSystemFault.Acquire(other.ValveMustBeClosedWhenMeasuringSystemFault);
                ValveCannotBeClosedOnSpecialDays.Acquire(other.ValveCannotBeClosedOnSpecialDays);
                ValvePINNeededForOpening.Acquire(other.ValvePINNeededForOpening);
                ValveEnablePin.Acquire(other.ValveEnablePin);
                ValveMandatoryTestOnLossInOpening.Acquire(other.ValveMandatoryTestOnLossInOpening);
                ValveMustBeClosedWhenEnableLeakageTestAndFail.Acquire(other.ValveMustBeClosedWhenEnableLeakageTestAndFail);
                ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Acquire(other.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute);
                ValveMustBeClosedWhenPressureIsOutOfRange.Acquire(other.ValveMustBeClosedWhenPressureIsOutOfRange);
                ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Acquire(other.ValveMustBeClosedWhenGasTemperatureIsOutOfRange);
                ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Acquire(other.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange);
                ValveMustBeClosedWhenAirDetectedIntoGasPipe.Acquire(other.ValveMustBeClosedWhenAirDetectedIntoGasPipe);
                ValveMustBeClosedWhenEarthquakeIsDetected.Acquire(other.ValveMustBeClosedWhenEarthquakeIsDetected);
                ValveMustBeClosedWhenBackflowEvent.Acquire(other.ValveMustBeClosedWhenBackflowEvent);
                ValveMustBeClosedWhenBatteryLowEvent.Acquire(other.ValveMustBeClosedWhenBatteryLowEvent);
                ValveMustBeClosedWhenOverflowEvent.Acquire(other.ValveMustBeClosedWhenOverflowEvent);
                ValveMustBeClosedWhenTamperingEvent.Acquire(other.ValveMustBeClosedWhenTamperingEvent);

                StartSensorErrorNotificationAlarm.Acquire(other.StartSensorErrorNotificationAlarm);
                StopSensorErrorNotificationAlarm.Acquire(other.StopSensorErrorNotificationAlarm);
                StartInverseFlowDetectedAlarm.Acquire(other.StartInverseFlowDetectedAlarm);
                StopInverseFlowDetectedAlarm.Acquire(other.StopInverseFlowDetectedAlarm);
                StartFlowrateOverflowDetectedAlarm.Acquire(other.StartFlowrateOverflowDetectedAlarm);
                StopFlowrateOverflowDetectedAlarm.Acquire(other.StopFlowrateOverflowDetectedAlarm);
                StartFlowrateOverloadDetectedAlarm.Acquire(other.StartFlowrateOverloadDetectedAlarm);
                StopFlowrateOverloadDetectedAlarm.Acquire(other.StopFlowrateOverloadDetectedAlarm);
                StartTamperingEventDetectedAlarm.Acquire(other.StartTamperingEventDetectedAlarm);
                StopTamperingEventDetectedAlarm.Acquire(other.StopTamperingEventDetectedAlarm);
                StartLowBatteryNotificationAlarm.Acquire(other.StartLowBatteryNotificationAlarm);
                StopLowBatteryNotificationAlarm.Acquire(other.StopLowBatteryNotificationAlarm);
                StartCriticalBatteryLevelNotificationAlarm.Acquire(other.StartCriticalBatteryLevelNotificationAlarm);
                StopCriticalBatteryLevelNotificationAlarm.Acquire(other.StopCriticalBatteryLevelNotificationAlarm);
                StartOutOfRangeTemperatureNotificationAlarm.Acquire(other.StartOutOfRangeTemperatureNotificationAlarm);
                StopOutOfRangeTemperatureNotificationAlarm.Acquire(other.StopOutOfRangeTemperatureNotificationAlarm);
                StartTemperatureReadNotificationAlarm.Acquire(other.StartTemperatureReadNotificationAlarm);
                StopTemperatureReadNotificationAlarm.Acquire(other.StopTemperatureReadNotificationAlarm);
                StartAirDetectionNotificationAlarm.Acquire(other.StartAirDetectionNotificationAlarm);
                StopAirDetectionNotificationAlarm.Acquire(other.StopAirDetectionNotificationAlarm);
                FirmwareIntegrityErrorNotificationAlarm.Acquire(other.FirmwareIntegrityErrorNotificationAlarm);
                StartOutOfRangePressureNotificationAlarm.Acquire(other.StartOutOfRangePressureNotificationAlarm);
                StopOutOfRangePressureNotificationAlarm.Acquire(other.StopOutOfRangePressureNotificationAlarm);
                EarthquakeNotificationAlarm.Acquire(other.EarthquakeNotificationAlarm);
                ValveClosedAlarmNotificationAlarm.Acquire(other.ValveClosedAlarmNotificationAlarm);
                StartOutOfRangeIntermediatePressureNotificationAlarm.Acquire(other.StartOutOfRangeIntermediatePressureNotificationAlarm);
                StopOutOfRangeIntermediatePressureNotificationAlarm.Acquire(other.StopOutOfRangeIntermediatePressureNotificationAlarm);
                FirmwareResetNotificationAlarm.Acquire(other.FirmwareResetNotificationAlarm);

                SetCommunicationBandCatMLte01.Acquire(other.SetCommunicationBandCatMLte01);
                SetCommunicationBandCatMLte02.Acquire(other.SetCommunicationBandCatMLte02);
                SetCommunicationBandCatMLte03.Acquire(other.SetCommunicationBandCatMLte03);
                SetCommunicationBandCatMLte04.Acquire(other.SetCommunicationBandCatMLte04);
                SetCommunicationBandCatMLte05.Acquire(other.SetCommunicationBandCatMLte05);
                SetCommunicationBandCatMLte08.Acquire(other.SetCommunicationBandCatMLte08);
                SetCommunicationBandCatMLte12.Acquire(other.SetCommunicationBandCatMLte12);
                SetCommunicationBandCatMLte13.Acquire(other.SetCommunicationBandCatMLte13);
                SetCommunicationBandCatMLte18.Acquire(other.SetCommunicationBandCatMLte18);
                SetCommunicationBandCatMLte19.Acquire(other.SetCommunicationBandCatMLte19);
                SetCommunicationBandCatMLte20.Acquire(other.SetCommunicationBandCatMLte20);
                SetCommunicationBandCatMLte25.Acquire(other.SetCommunicationBandCatMLte25);
                SetCommunicationBandCatMLte26.Acquire(other.SetCommunicationBandCatMLte26);
                SetCommunicationBandCatMLte27.Acquire(other.SetCommunicationBandCatMLte27);
                SetCommunicationBandCatMLte28.Acquire(other.SetCommunicationBandCatMLte28);
                SetCommunicationBandCatMLte31.Acquire(other.SetCommunicationBandCatMLte31);
                SetCommunicationBandCatMLte66.Acquire(other.SetCommunicationBandCatMLte66);
                SetCommunicationBandCatMLte72.Acquire(other.SetCommunicationBandCatMLte72);
                SetCommunicationBandCatMLte73.Acquire(other.SetCommunicationBandCatMLte73);
                SetCommunicationBandCatMLte85.Acquire(other.SetCommunicationBandCatMLte85);

                SetCommunicationBandNBIoTLte01.Acquire(other.SetCommunicationBandNBIoTLte01);
                SetCommunicationBandNBIoTLte02.Acquire(other.SetCommunicationBandNBIoTLte02);
                SetCommunicationBandNBIoTLte03.Acquire(other.SetCommunicationBandNBIoTLte03);
                SetCommunicationBandNBIoTLte04.Acquire(other.SetCommunicationBandNBIoTLte04);
                SetCommunicationBandNBIoTLte05.Acquire(other.SetCommunicationBandNBIoTLte05);
                SetCommunicationBandNBIoTLte08.Acquire(other.SetCommunicationBandNBIoTLte08);
                SetCommunicationBandNBIoTLte12.Acquire(other.SetCommunicationBandNBIoTLte12);
                SetCommunicationBandNBIoTLte13.Acquire(other.SetCommunicationBandNBIoTLte13);
                SetCommunicationBandNBIoTLte18.Acquire(other.SetCommunicationBandNBIoTLte18);
                SetCommunicationBandNBIoTLte19.Acquire(other.SetCommunicationBandNBIoTLte19);
                SetCommunicationBandNBIoTLte20.Acquire(other.SetCommunicationBandNBIoTLte20);
                SetCommunicationBandNBIoTLte25.Acquire(other.SetCommunicationBandNBIoTLte25);
                SetCommunicationBandNBIoTLte28.Acquire(other.SetCommunicationBandNBIoTLte28);
                SetCommunicationBandNBIoTLte31.Acquire(other.SetCommunicationBandNBIoTLte31);
                SetCommunicationBandNBIoTLte66.Acquire(other.SetCommunicationBandNBIoTLte66);
                SetCommunicationBandNBIoTLte71.Acquire(other.SetCommunicationBandNBIoTLte71);
                SetCommunicationBandNBIoTLte72.Acquire(other.SetCommunicationBandNBIoTLte72);
                SetCommunicationBandNBIoTLte73.Acquire(other.SetCommunicationBandNBIoTLte73);
                SetCommunicationBandNBIoTLte85.Acquire(other.SetCommunicationBandNBIoTLte85);

                ValveOutputState = other.ValveOutputState;
                LeakageTestDuration.Acquire(other.LeakageTestDuration);
                LeakageGasFlow.Acquire(other.LeakageGasFlow);
                FirmwareKDL.Acquire(other.FirmwareKDL);
                FirmwareHashTag.Acquire(other.FirmwareHashTag);
                KeyC.Acquire(other.KeyC);
                PushFrequency1.Acquire(other.PushFrequency1);
                PushFrequency2.Acquire(other.PushFrequency2);
                NBIoTMode.Acquire(other.NBIoTMode);
                CurrentPairingCommunicationModule.Acquire(other.CurrentPairingCommunicationModule);
            }

            return this;
        }
    }
}
