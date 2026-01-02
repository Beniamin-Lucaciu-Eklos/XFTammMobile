using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Values;
using TammMobile.Core.Devices.Values.Historical.Enrolling;
using TammMobile.Core.Devices.Values.Water;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Devices
{
    public partial class DeviceValues : DeviceIdentity, IDeviceValues
    {
        protected List<IDeviceValue> _values;

        public DeviceValues(string id, IDeviceModel model, ITrnLogger logger)
            : base(id, null, model, logger)
        {
        }

        protected override void Initialize(string id, string companyId, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string supplyPointCode, IDeviceModel model, string deviceID, string manufacturerID, string metrologicalFirmwareVersion, string nonMetrologicalFirmwareVersion, string firmwareVersion, ITrnLogger logger)
        {
            base.Initialize(id, companyId, serialNumber, imFrameCounter, mgFrameCounter, supplyPointCode, model, deviceID, manufacturerID, metrologicalFirmwareVersion, nonMetrologicalFirmwareVersion, firmwareVersion, logger);

            InitializeValues();
        }

        protected void InitializeValues()
        {
            _values = new List<IDeviceValue>();

            LdnUIBoard = AddDeviceValue<string>(nameof(LdnUIBoard));
            AssociatedMeterSerialNumber = AddDeviceValue<string>(nameof(AssociatedMeterSerialNumber));
            DeviceClass = AddDeviceValue<string>(nameof(DeviceClass));
            DeviceCode = AddDeviceValue<string>(nameof(DeviceCode));

            Disco = AddDeviceValue<string>(nameof(Disco));

            FirmwareUpdateModality = AddDeviceValue<DeviceAssociationKind>(nameof(FirmwareUpdateModality));
            FirmwareInitiatePreProtectedMessages = AddDeviceValue<List<PreProtectedInfo>>(nameof(FirmwareInitiatePreProtectedMessages));
            FirmwareImagePathFileName = AddDeviceValue<string>(nameof(FirmwareImagePathFileName));
            FirmwareImageKDL = AddDeviceValue<byte[]>(nameof(FirmwareImageKDL));
            FirmwareImageHashTag = AddDeviceValue<byte[]>(nameof(FirmwareImageHashTag));
            FirmwareKeyC = AddDeviceValue<byte[]>(nameof(FirmwareKeyC));
            FirmwareOperation = AddDeviceValue<FirmwareOperation>(nameof(FirmwareOperation));

            Status = AddDeviceValue<DeviceStatus>(StatusArgs.PropertyName);
            CurrentDiagnostics = AddDeviceValue<CurrentDiagnosticsFlags>(nameof(CurrentDiagnostics));
            CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), new TammMissingDeviceValueException());
            ModemCurrentDiagnostics = AddDeviceValue<CurrentDiagnosticsFlags>(nameof(ModemCurrentDiagnostics));
            ModemCurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), new TammMissingDeviceValueException());

            AlarmMask = AddDeviceValue<AlarmMaskFlags>(nameof(AlarmMask));
            AlarmMask.SetValue(new AlarmMaskFlags(), new TammMissingDeviceValueException());

            LocalDateTime = new DeviceLocalDateTime(this);
            DeviceLocalDate = AddDeviceValue<string>(nameof(DeviceLocalDate));
            DeviceLocalTime = AddDeviceValue<string>(nameof(DeviceLocalTime));

            DaylightSavingsEnabled = AddDeviceValue<bool>(nameof(DaylightSavingsEnabled));
            TimeZone = AddDeviceValue<KnownTimeZoneValue?>(nameof(TimeZone));

            StartOfConventionalGasDay = AddDeviceValue<TimeSpan?>(nameof(StartOfConventionalGasDay));

            IsSacCommunicationEnabled = AddDeviceValue<bool>(nameof(IsSacCommunicationEnabled));

            AwakeningTime1 = AddDeviceValue<TimeSpan?>(nameof(AwakeningTime1));
            AwakeningTime2 = AddDeviceValue<TimeSpan?>(nameof(AwakeningTime2));
            AwakeningTime3 = AddDeviceValue<TimeSpan?>(nameof(AwakeningTime3));
            AwakeningTime4 = AddDeviceValue<TimeSpan?>(nameof(AwakeningTime4));
            AwakeningTime5 = AddDeviceValue<TimeSpan?>(nameof(AwakeningTime5));
            AwakeningTimes = new List<IDeviceValue<TimeSpan?>>(new IDeviceValue<TimeSpan?>[] { AwakeningTime1, AwakeningTime2, AwakeningTime3, AwakeningTime4, AwakeningTime5 });
            WakeUpDurationMinutes = AddDeviceValue<int?>(nameof(WakeUpDurationMinutes));

            PM1RandomAwakeningTime = AddDeviceValue<TimeSpan?>(nameof(PM1RandomAwakeningTime));

            Apn = AddDeviceValue<string>(nameof(Apn));
            Apn2 = AddDeviceValue<string>(nameof(Apn2));
            Username = AddDeviceValue<string>(nameof(Username));
            Username2 = AddDeviceValue<string>(nameof(Username2));
            Password = AddDeviceValue<string>(nameof(Password));
            Password2 = AddDeviceValue<string>(nameof(Password2));

            IPAddress = AddDeviceValue<string>(nameof(IPAddress));
            Port = AddDeviceValue<string>(nameof(Port));

            InternalIPAddress = AddDeviceValue<string>(nameof(InternalIPAddress));
            InternalPort = AddDeviceValue<string>(nameof(InternalPort));
            PLMN = AddDeviceValue<uint?>(nameof(PLMN));

            SimPin = AddDeviceValue<string>(nameof(SimPin));
            SimPin2 = AddDeviceValue<string>(nameof(SimPin2));
            SimTelephoneNumber = new TMDeviceValue<string>(nameof(SimTelephoneNumber));
            SimTelephoneNumber2 = new TMDeviceValue<string>(nameof(SimTelephoneNumber2));
            ICCIDEmbeddedSim = new TMDeviceValue<string>(nameof(ICCIDEmbeddedSim));
            ICCIDExternalSim = new TMDeviceValue<string>(nameof(ICCIDExternalSim));
            IsSimOnChip = new TMDeviceValue<bool>(nameof(IsSimOnChip));

            Client1 = AddDeviceValue<RemoteClient>(nameof(Client1));
            Client2 = AddDeviceValue<RemoteClient>(nameof(Client2));

            InstantGSMSignalDB = AddDeviceValue<double>(nameof(InstantGSMSignalDB));
            GSMSignal = AddDeviceValue<short>(nameof(GSMSignal));
            PP3CellInfo = AddDeviceValue<string>(nameof(PP3CellInfo));
            PM1NetworkStatus = AddDeviceValue<UniTSPM1NetworkStatusModeFlags>(nameof(PM1NetworkStatus));
            MaxDurationMinutes = AddDeviceValue<byte>(nameof(MaxDurationMinutes));
            InterPacketDelay = AddDeviceValue<byte>(nameof(InterPacketDelay));

            GsmStatus = AddDeviceValue<GsmStatus>(nameof(GsmStatus));
            ModemNetworkStatus = AddDeviceValue<ModemNetworkStatus>(nameof(ModemNetworkStatus));
            ModemStatus = AddDeviceValue<ModemStatus>(nameof(ModemStatus));

            RFChannel = AddDeviceValue<PhysicalChannel?>(nameof(RFChannel));

            PhysicalChannelInformationPlan = AddDeviceValue<PhysicalChannelInformationPlan>(nameof(PhysicalChannelInformationPlan));
            PhysicalChannelInformationPlan2 = AddDeviceValue<PhysicalChannelInformationPlan>(nameof(PhysicalChannelInformationPlan2));
            PhysicalChannelInformationPlan3 = AddDeviceValue<PhysicalChannelInformationPlan>(nameof(PhysicalChannelInformationPlan3));
            PhysicalChannelInformationPlan4 = AddDeviceValue<PhysicalChannelInformationPlan>(nameof(PhysicalChannelInformationPlan4));
            PhysicalChannelInformationPlan5 = AddDeviceValue<PhysicalChannelInformationPlan>(nameof(PhysicalChannelInformationPlan5));
            PhysicalChannelInformationPlan6 = AddDeviceValue<PhysicalChannelInformationPlan>(nameof(PhysicalChannelInformationPlan6));

            PM1TransmittingERPower = AddDeviceValue<PM1PowerLevel>(nameof(PM1TransmittingERPower));
            PM1TransmittingERPower2 = AddDeviceValue<PM1PowerLevel>(nameof(PM1TransmittingERPower2));
            PM1TransmittingERPower3 = AddDeviceValue<PM1PowerLevel>(nameof(PM1TransmittingERPower3));
            PM1TransmittingERPower4 = AddDeviceValue<PM1PowerLevel>(nameof(PM1TransmittingERPower4));
            PM1TransmittingERPower5 = AddDeviceValue<PM1PowerLevel>(nameof(PM1TransmittingERPower4));
            PM1TransmittingERPower6 = AddDeviceValue<PM1PowerLevel>(nameof(PM1TransmittingERPower6));

            PM1AffiliationModality = AddDeviceValue<PM1AffiliationModality>(nameof(PM1AffiliationModality));

            Battery0 = AddDeviceValue<BatteryInfo>(nameof(Battery0));
            Battery1 = AddDeviceValue<BatteryInfo>(nameof(Battery1));
            BatteryM1 = AddDeviceValue<BatteryInfo>(nameof(BatteryM1));
            BatteryM2 = AddDeviceValue<BatteryInfo>(nameof(BatteryM2));
            BatteryM3 = AddDeviceValue<BatteryInfo>(nameof(BatteryM3));
            BatteryM4 = AddDeviceValue<BatteryInfo>(nameof(BatteryM4));
            BatteryChangeSettings = AddDeviceValue<BatteryChangeSettings>(nameof(BatteryChangeSettings));
            BatteryPerc0 = AddDeviceValue<int?>(nameof(BatteryPerc0));
            BatteryPerc1 = AddDeviceValue<int?>(nameof(BatteryPerc1));

            VE = AddDeviceValue<double>(nameof(VE));
            VME = AddDeviceValue<double>(nameof(VME));
            QB = AddDeviceValue<double>(nameof(QB));
            QM = AddDeviceValue<double>(nameof(QM));
            VM = AddDeviceValue<double>(nameof(VM));
            VB = AddDeviceValue<double>(nameof(VB));
            AverageHourConvertedFlow = AddDeviceValue<double>(nameof(AverageHourConvertedFlow));
            AverageHourNotConvertedFlow = AddDeviceValue<double>(nameof(AverageHourNotConvertedFlow));
            AverageHourPressure = AddDeviceValue<double>(nameof(AverageHourPressure));
            AverageHourTemperature = AddDeviceValue<double>(nameof(AverageHourTemperature));
            CurrentPressure = AddDeviceValue<double>(nameof(CurrentPressure));
            CurrentTemperature = AddDeviceValue<double>(nameof(CurrentTemperature));
            MinimumPressureThreshold = AddDeviceValue<double>(nameof(MinimumPressureThreshold));
            MaximumPressureThreshold = AddDeviceValue<double>(nameof(MaximumPressureThreshold));
            LowPressureThreshold = AddDeviceValue<double>(nameof(LowPressureThreshold));
            HighPressureThreshold = AddDeviceValue<double>(nameof(HighPressureThreshold));
            MaximumFlowrateThreshold = AddDeviceValue<double>(nameof(MaximumFlowrateThreshold));
            HighFlowrateThreshold = AddDeviceValue<double>(nameof(HighFlowrateThreshold));

            ValveState = AddDeviceValue<bool>(nameof(ValveState));
            ValveControlState = AddDeviceValue<ValveControlStateValue?>(nameof(ValveControlState));
            ValveLastClosureCauseSsmIcon250Lte = AddDeviceValue<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>(nameof(ValveLastClosureCauseSsmIcon250Lte));

            ValveClosedDueToCommunicationAbsenceForFewDays = AddDeviceValue<bool>(nameof(ValveClosedDueToCommunicationAbsenceForFewDays));
            ValveClosedDueToFewTamperingAttempts = AddDeviceValue<bool>(nameof(ValveClosedDueToFewTamperingAttempts));
            ValveClosedDueToBatteryLevelBelowDefinedValue = AddDeviceValue<bool>(nameof(ValveClosedDueToBatteryLevelBelowDefinedValue));
            ValveClosedDueToUnauthorizedBatteryChange = AddDeviceValue<bool>(nameof(ValveClosedDueToUnauthorizedBatteryChange));
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = AddDeviceValue<bool>(nameof(ValveClosedDueToBatteryChangeTimeExceededMaximumLimit));
            ValveClosedDueToMeasuringSystemFault = AddDeviceValue<bool>(nameof(ValveClosedDueToMeasuringSystemFault));
            ValveClosedDueToRemoteOrLocalCommand = AddDeviceValue<bool>(nameof(ValveClosedDueToRemoteOrLocalCommand));
            ValveClosedDueToExhaustedPasswordAttempts = AddDeviceValue<bool>(nameof(ValveClosedDueToExhaustedPasswordAttempts));
            ValveClosedDueToExhaustedOpenAttempsDuringLeak = AddDeviceValue<bool>(nameof(ValveClosedDueToExhaustedOpenAttempsDuringLeak));

            ValveMustBeClosedWhenCommAbsenceForAConfigurableTime = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenCommAbsenceForAConfigurableTime));
            ValveNumberOfDaysWithoutCommsThreshold = AddDeviceValue<ushort?>(nameof(ValveNumberOfDaysWithoutCommsThreshold));
            ValveMustBeClosedWhenTamperingAttemptsAboveThreshold = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenTamperingAttemptsAboveThreshold));
            ValveTamperingAttemptsThreshold = AddDeviceValue<uint?>(nameof(ValveTamperingAttemptsThreshold));
            ValveMustBeClosedWhenCriticalBatteryLevel = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenCriticalBatteryLevel));
            ValveMustBeClosedWhenUnauthorizedBatteryChange = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenUnauthorizedBatteryChange));
            ValveMustBeClosedWhenTooLongBatteryChange = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenTooLongBatteryChange));
            ValveMustBeClosedWhenMeasuringSystemFault = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenMeasuringSystemFault));
            ValveCannotBeClosedOnSpecialDays = AddDeviceValue<bool>(nameof(ValveCannotBeClosedOnSpecialDays));
            ValveMustBeClosedWhenTamperingEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenTamperingEvent));
            ValveMustBeClosedWhenOverflowEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenOverflowEvent));
            ValveMustBeClosedWhenBackflowEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenBackflowEvent));
            ValveMustBeClosedWhenBatteryLowEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenBatteryLowEvent));
            ValvePINNeededForOpening = AddDeviceValue<bool>(nameof(ValvePINNeededForOpening));
            ValveEnablePin = AddDeviceValue<string>(nameof(ValveEnablePin));
            ValveMandatoryTestOnLossInOpening = AddDeviceValue<bool>(nameof(ValveMandatoryTestOnLossInOpening));

            ValveMustBeClosedWhenBackflowEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenBackflowEvent));
            ValveMustBeClosedWhenBatteryLowEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenBatteryLowEvent));
            ValveMustBeClosedWhenOverflowEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenOverflowEvent));
            ValveMustBeClosedWhenTamperingEvent = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenTamperingEvent));

            //SSM Icon 250 LTE only (TODO?)
            ValveMustBeClosedWhenEnableLeakageTestAndFail = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenEnableLeakageTestAndFail));
            ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute));
            ValveMustBeClosedWhenPressureIsOutOfRange = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenPressureIsOutOfRange));
            ValveMustBeCloseWhenPowerRestoredAfterInterruption = AddDeviceValue<bool>(nameof(ValveMustBeCloseWhenPowerRestoredAfterInterruption));
            ValveMustBeClosedWhenGasTemperatureIsOutOfRange = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenGasTemperatureIsOutOfRange));
            ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange));
            ValveMustBeClosedWhenAirDetectedIntoGasPipe = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenAirDetectedIntoGasPipe));
            ValveMustBeClosedWhenEarthquakeIsDetected = AddDeviceValue<bool>(nameof(ValveMustBeClosedWhenEarthquakeIsDetected));

            SetCommunicationBandCatMLte01 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte01));
            SetCommunicationBandCatMLte02 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte02));
            SetCommunicationBandCatMLte03 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte03));
            SetCommunicationBandCatMLte04 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte04));
            SetCommunicationBandCatMLte05 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte05));
            SetCommunicationBandCatMLte08 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte08));
            SetCommunicationBandCatMLte12 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte12));
            SetCommunicationBandCatMLte13 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte13));
            SetCommunicationBandCatMLte18 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte18));
            SetCommunicationBandCatMLte19 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte19));
            SetCommunicationBandCatMLte20 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte20));
            SetCommunicationBandCatMLte25 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte25));
            SetCommunicationBandCatMLte26 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte26));
            SetCommunicationBandCatMLte27 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte27));
            SetCommunicationBandCatMLte28 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte28));
            SetCommunicationBandCatMLte31 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte31));
            SetCommunicationBandCatMLte66 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte66));
            SetCommunicationBandCatMLte72 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte72));
            SetCommunicationBandCatMLte73 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte73));
            SetCommunicationBandCatMLte85 = AddDeviceValue<bool>(nameof(SetCommunicationBandCatMLte85));

            SetCommunicationBandNBIoTLte01 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte01));
            SetCommunicationBandNBIoTLte02 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte02));
            SetCommunicationBandNBIoTLte03 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte03));
            SetCommunicationBandNBIoTLte04 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte04));
            SetCommunicationBandNBIoTLte05 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte05));
            SetCommunicationBandNBIoTLte08 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte08));
            SetCommunicationBandNBIoTLte12 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte12));
            SetCommunicationBandNBIoTLte13 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte13));
            SetCommunicationBandNBIoTLte18 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte18));
            SetCommunicationBandNBIoTLte19 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte19));
            SetCommunicationBandNBIoTLte20 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte20));
            SetCommunicationBandNBIoTLte25 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte25));
            SetCommunicationBandNBIoTLte28 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte28));
            SetCommunicationBandNBIoTLte31 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte31));
            SetCommunicationBandNBIoTLte66 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte66));
            SetCommunicationBandNBIoTLte71 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte71));
            SetCommunicationBandNBIoTLte72 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte72));
            SetCommunicationBandNBIoTLte73 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte73));
            SetCommunicationBandNBIoTLte85 = AddDeviceValue<bool>(nameof(SetCommunicationBandNBIoTLte85));

            LeakageTestDuration = AddDeviceValue<ushort?>(nameof(LeakageTestDuration));
            LeakageGasFlow = AddDeviceValue<ushort?>(nameof(LeakageGasFlow));

            EnergyLoadProfileCount = AddDeviceValue<uint>(nameof(EnergyLoadProfileCount));

            DailyLoadProfileInUse = AddDeviceValue<uint>(nameof(DailyLoadProfileInUse));
            DailyLoadProfileCount = AddDeviceValue<uint>(nameof(DailyLoadProfileCount));

            HourlyLoadProfileInUse = AddDeviceValue<uint>(nameof(HourlyLoadProfileInUse));
            HourlyLoadProfileCount = AddDeviceValue<uint>(nameof(HourlyLoadProfileCount));

            MetrologicalEventDownloadableRecords = AddDeviceValue<uint>(nameof(MetrologicalEventDownloadableRecords));
            MetrologicalEventLogbookEntriesCount = AddDeviceValue<uint>(nameof(MetrologicalEventLogbookEntriesCount));

            NonMetrologicalEventDownloadableRecords = AddDeviceValue<uint>(nameof(NonMetrologicalEventDownloadableRecords));
            EventLogbookEntriesCount = AddDeviceValue<uint>(nameof(EventLogbookEntriesCount));

            NotEnrolledDetectedListDownloadableRecords = AddDeviceValue<uint>(nameof(NotEnrolledDetectedListDownloadableRecords));
            NotEnrolledDetectedListEntriesCount = AddDeviceValue<uint>(nameof(NotEnrolledDetectedListEntriesCount));

            EnrolledDetectedListDownloadableRecords = AddDeviceValue<uint>(nameof(EnrolledDetectedListDownloadableRecords));
            EnrolledDetectedListEntriesCount = AddDeviceValue<uint>(nameof(EnrolledDetectedListEntriesCount));

            WhiteListDevicesDownloadableRecords = AddDeviceValue<uint>(nameof(WhiteListDevicesDownloadableRecords));
            WhiteListDevicesEntriesCount = AddDeviceValue<uint>(nameof(WhiteListDevicesEntriesCount));

            BlackListDevicesDownloadableRecords = AddDeviceValue<uint>(nameof(BlackListDevicesDownloadableRecords));
            BlackListDevicesEntriesCount = AddDeviceValue<uint>(nameof(BlackListDevicesEntriesCount));

            IsCurrentDiagnosticsToBeReset = AddDeviceValue<bool>(nameof(IsCurrentDiagnosticsToBeReset));
            IsMetrologicalEventToBeReset = AddDeviceValue<bool>(nameof(IsMetrologicalEventToBeReset));
            IsNonMetrologicalEventToBeReset = AddDeviceValue<bool>(nameof(IsNonMetrologicalEventToBeReset));
            IsNotEnrolledListToBeReset = AddDeviceValue<bool>(nameof(IsNotEnrolledListToBeReset));
            IsEnrolledListToBeReset = AddDeviceValue<bool>(nameof(IsEnrolledListToBeReset));
            IsWhiteListToBeReset = AddDeviceValue<bool>(nameof(IsWhiteListToBeReset));
            IsBlackListToBeReset = AddDeviceValue<bool>(nameof(IsBlackListToBeReset));

            IsDailyTotalizersToBeDownloaded = AddDeviceValue<bool>(nameof(IsDailyTotalizersToBeDownloaded));
            IsTotalizersReadingsToBeDownloaded = AddDeviceValue<bool>(nameof(IsTotalizersReadingsToBeDownloaded));
            IsMetrologicalEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsMetrologicalEventsToBeDownloaded));
            IsNonMetrologicalEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsNonMetrologicalEventsToBeDownloaded));
            IsAlarmEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsAlarmEventsToBeDownloaded));
            IsEarthquakeEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsEarthquakeEventsToBeDownloaded));

            IsNotEnrolledListToBeDownloaded = AddDeviceValue<bool>(nameof(IsNotEnrolledListToBeDownloaded));
            IsEnrolledListToBeDownloaded = AddDeviceValue<bool>(nameof(IsEnrolledListToBeDownloaded));
            IsWhiteListToBeDownloaded = AddDeviceValue<bool>(nameof(IsWhiteListToBeDownloaded));
            IsBlackListToBeDownloaded = AddDeviceValue<bool>(nameof(IsBlackListToBeDownloaded));
            IsLogSlave3ToBeDownloaded = AddDeviceValue<bool>(nameof(IsLogSlave3ToBeDownloaded));
            IsLogSlave4ToBeDownloaded = AddDeviceValue<bool>(nameof(IsLogSlave4ToBeDownloaded));
            IsLogSlave5ToBeDownloaded = AddDeviceValue<bool>(nameof(IsLogSlave5ToBeDownloaded));
            IsAlarmsDatabaseToBeDownloaded = AddDeviceValue<bool>(nameof(IsAlarmsDatabaseToBeDownloaded));
            IsEventsDatabaseToBeDownloaded = AddDeviceValue<bool>(nameof(IsEventsDatabaseToBeDownloaded));
            IsTraceHourPressureToBeDownloaded = AddDeviceValue<bool>(nameof(IsTraceHourPressureToBeDownloaded));
            IsTraceHourTemperatureToBeDownloaded = AddDeviceValue<bool>(nameof(IsTraceHourTemperatureToBeDownloaded));
            IsTraceHourNonConvertedFlowToBeDownloaded = AddDeviceValue<bool>(nameof(IsTraceHourNonConvertedFlowToBeDownloaded));
            IsTraceHourConvertedFlowToBeDownloaded = AddDeviceValue<bool>(nameof(IsTraceHourConvertedFlowToBeDownloaded));

            CloningOperations = AddDeviceValue<List<DeviceOperationKind>>(nameof(CloningOperations));
            CloneConfigurationMode = AddDeviceValue<CloneConfigurationMode>(nameof(CloneConfigurationMode));
            CloneFilePath = AddDeviceValue<string>(nameof(CloneFilePath));

            IMSetupPermissions = AddDeviceValue<DLMSIMSetupInfo>(nameof(IMSetupPermissions));

            Enigma = new EnigmaDeviceValues(this);

            Janz = new JanzDeviceValues(this);

            ElsterRawData = AddDeviceValue<string>(nameof(ElsterRawData));

            PulseWeightVM = AddDeviceValue<float>(nameof(PulseWeightVM));
            AssociatedMeterSize = AddDeviceValue<Calibro>(nameof(AssociatedMeterSize));
            CO2CTR = AddDeviceValue<float>(nameof(CO2CTR));
            H2CTR = AddDeviceValue<float>(nameof(H2CTR));
            PCSCTR = AddDeviceValue<float>(nameof(PCSCTR));
            DGasCTR = AddDeviceValue<float>(nameof(DGasCTR));

            PushFrequency1 = AddDeviceValue<uint?>(nameof(PushFrequency1));
            PushFrequency2 = AddDeviceValue<uint?>(nameof(PushFrequency2));

            ImportedActiveEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedActiveEnergyTotalizer));
            DemandActiveEnergyImportScaler = AddDeviceValue<sbyte>(nameof(DemandActiveEnergyImportScaler));
            TotalActiveEnergyImportScaler = AddDeviceValue<sbyte>(nameof(TotalActiveEnergyImportScaler));
            MaxActiveEnergyImportScaler = AddDeviceValue<sbyte>(nameof(MaxActiveEnergyImportScaler));
            LoggedMaxDemand1 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand1));
            LoggedMaxDemand2 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand2));
            LoggedMaxDemand3 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand3));
            LoggedMaxDemand4 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand4));
            LoggedMaxDemand5 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand5));
            LoggedMaxDemand6 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand6));

            ExportedActiveEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedActiveEnergyTotalizer));

            ImportedApparentEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedApparentEnergyTotalizer));
            ExportedApparentEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedApparentEnergyTotalizer));

            ImportedApparentEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedApparentEnergyTotalizer));
            ExportedApparentEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedApparentEnergyTotalizer));

            ImportedReactiveEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedReactiveEnergyTotalizer));
            ExportedReactiveEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedReactiveEnergyTotalizer));

            ImportedReactiveInductiveEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedReactiveInductiveEnergyTotalizer));
            ImportedReactiveCapacitiveEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedReactiveCapacitiveEnergyTotalizer));
            ExportedReactiveInductiveEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedReactiveInductiveEnergyTotalizer));
            ExportedReactiveCapacitiveEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedReactiveCapacitiveEnergyTotalizer));

            ImportedApparentEnergyTotalizer = AddDeviceValue<double>(nameof(ImportedApparentEnergyTotalizer));
            ExportedApparentEnergyTotalizer = AddDeviceValue<double>(nameof(ExportedApparentEnergyTotalizer));

            ReactiveInductiveEnergyTotalizer = AddDeviceValue<double>(nameof(ReactiveInductiveEnergyTotalizer));
            ReactiveCapacitiveEnergyTotalizer = AddDeviceValue<double>(nameof(ReactiveCapacitiveEnergyTotalizer));

            ImportedActiveEnergyL1Totalizer = AddDeviceValue<double>(nameof(ImportedActiveEnergyL1Totalizer));
            ImportedActiveEnergyL2Totalizer = AddDeviceValue<double>(nameof(ImportedActiveEnergyL2Totalizer));
            ImportedActiveEnergyL3Totalizer = AddDeviceValue<double>(nameof(ImportedActiveEnergyL3Totalizer));

            ExportedActiveEnergyL1Totalizer = AddDeviceValue<double>(nameof(ExportedActiveEnergyL1Totalizer));
            ExportedActiveEnergyL2Totalizer = AddDeviceValue<double>(nameof(ExportedActiveEnergyL2Totalizer));
            ExportedActiveEnergyL3Totalizer = AddDeviceValue<double>(nameof(ExportedActiveEnergyL3Totalizer));

            ImportedActivePeakPower = AddDeviceValue<double>(nameof(ImportedActivePeakPower));
            ExportedActivePeakPower = AddDeviceValue<double>(nameof(ExportedActivePeakPower));

            InstantaneousActivePowerImport = AddDeviceValue<double>(nameof(InstantaneousActivePowerImport));
            InstantaneousActivePowerExport = AddDeviceValue<double>(nameof(InstantaneousActivePowerExport));
            TraceEnergySearchResult = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(TraceEnergySearchResult));
            BillingProfileSearchResult = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(BillingProfileSearchResult));
            DailyEnergySamples = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(DailyEnergySamples));
            LastEnergyActiveImpSearch = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(LastEnergyActiveImpSearch));
            LastEnergyActiveExpSearch = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(LastEnergyActiveExpSearch));
            LastEnergyReactiveQISearch = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(LastEnergyReactiveQISearch));
            LastEnergyReactiveQIISearch = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(LastEnergyReactiveQIISearch));
            LastEnergyReactiveQIIISearch = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(LastEnergyReactiveQIIISearch));
            LastEnergyReactiveQIVSearch = AddDeviceValue<DeviceMeasuresSearchResult>(nameof(LastEnergyReactiveQIVSearch));

            InstantaneousCurrent = AddDeviceValue<double>(nameof(InstantaneousCurrent));
            InstantaneousCurrentL1 = AddDeviceValue<double>(nameof(InstantaneousCurrentL1));
            InstantaneousCurrentL2 = AddDeviceValue<double>(nameof(InstantaneousCurrentL2));
            InstantaneousCurrentL3 = AddDeviceValue<double>(nameof(InstantaneousCurrentL3));

            InstantaneousVoltage = AddDeviceValue<double>(nameof(InstantaneousVoltage));
            InstantaneousVoltageL1 = AddDeviceValue<double>(nameof(InstantaneousVoltageL1));
            InstantaneousVoltageL2 = AddDeviceValue<double>(nameof(InstantaneousVoltageL2));
            InstantaneousVoltageL3 = AddDeviceValue<double>(nameof(InstantaneousVoltageL3));

            InstantaneousPowerFactor = AddDeviceValue<double>(nameof(InstantaneousPowerFactor));
            InstantaneousPowerFactorL1 = AddDeviceValue<double>(nameof(InstantaneousPowerFactorL1));
            InstantaneousPowerFactorL2 = AddDeviceValue<double>(nameof(InstantaneousPowerFactorL2));
            InstantaneousPowerFactorL3 = AddDeviceValue<double>(nameof(InstantaneousPowerFactorL3));

            LoggedMaxDemand1 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand1));
            LoggedMaxDemand2 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand2));
            LoggedMaxDemand3 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand3));
            LoggedMaxDemand4 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand4));
            LoggedMaxDemand5 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand5));
            LoggedMaxDemand6 = AddDeviceValue<Tuple<ulong, ulong?>>(nameof(LoggedMaxDemand6));

            InstantaneousVoltageCurrentDisplacementAngle = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngle));
            InstantaneousVoltageCurrentDisplacementAngleL1 = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL1));
            InstantaneousVoltageCurrentDisplacementAngleL2 = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL2));
            InstantaneousVoltageCurrentDisplacementAngleL3 = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL3));

            InstantaneousVoltageDisplacementAngle = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngle));
            InstantaneousVoltageDisplacementAngleL3L1 = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL3L1));
            InstantaneousVoltageDisplacementAngleL3L2 = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL3L2));
            InstantaneousVoltageDisplacementAngleL2L1 = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL2L1));

            EventsLogbookSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(EventsLogbookSearchResult));
            EventsLogbookEntriesInUse = AddDeviceValue<uint>(nameof(EventsLogbookEntriesInUse));
            EventsLogbookEntriesCount = AddDeviceValue<uint>(nameof(EventsLogbookEntriesCount));

            PowerContractEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(PowerContractEventsSearchResult));
            PowerContractEventEntriesInUse = AddDeviceValue<uint>(nameof(PowerContractEventEntriesInUse));
            PowerContractEventEntriesCount = AddDeviceValue<uint>(nameof(PowerContractEventEntriesCount));

            FirmwareEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(FirmwareEventsSearchResult));
            FirmwareEventEntriesInUse = AddDeviceValue<uint>(nameof(FirmwareEventEntriesInUse));
            FirmwareEventEntriesCount = AddDeviceValue<uint>(nameof(FirmwareEventEntriesCount));

            SynchronizationEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(SynchronizationEventsSearchResult));
            SynchronizationEventEntriesInUse = AddDeviceValue<uint>(nameof(SynchronizationEventEntriesInUse));
            SynchronizationEventEntriesCount = AddDeviceValue<uint>(nameof(SynchronizationEventEntriesCount));

            ConfigurationEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(ConfigurationEventsSearchResult));
            ConfigurationEventEntriesInUse = AddDeviceValue<uint>(nameof(ConfigurationEventEntriesInUse));
            ConfigurationEventEntriesCount = AddDeviceValue<uint>(nameof(ConfigurationEventEntriesCount));

            DisconnectControlEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(DisconnectControlEventsSearchResult));
            DisconnectControlEventEntriesInUse = AddDeviceValue<uint>(nameof(DisconnectControlEventEntriesInUse));
            DisconnectControlEventEntriesCount = AddDeviceValue<uint>(nameof(DisconnectControlEventEntriesCount));

            PowerQualityEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(PowerQualityEventsSearchResult));
            PowerQualityEventEntriesInUse = AddDeviceValue<uint>(nameof(PowerQualityEventEntriesInUse));
            PowerQualityEventEntriesCount = AddDeviceValue<uint>(nameof(PowerQualityEventEntriesCount));

            FinishedPowerQualityEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(FinishedPowerQualityEventsSearchResult));
            FinishedPowerEventQualityEntriesInUse = AddDeviceValue<uint>(nameof(FinishedPowerEventQualityEntriesInUse));
            FinishedPowerEventQualityEntriesCount = AddDeviceValue<uint>(nameof(FinishedPowerEventQualityEntriesCount));

            FraudDetectionEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(FraudDetectionEventsSearchResult));
            FraudDetectionEventEntriesInUse = AddDeviceValue<uint>(nameof(FraudDetectionEventEntriesInUse));
            FraudDetectionEventEntriesCount = AddDeviceValue<uint>(nameof(FraudDetectionEventEntriesCount));

            DemandManagementEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(DemandManagementEventsSearchResult));
            DemandManagementEventEntriesInUse = AddDeviceValue<uint>(nameof(DemandManagementEventEntriesInUse));
            DemandManagementEventEntriesCount = AddDeviceValue<uint>(nameof(DemandManagementEventEntriesCount));

            CommonEventsSearchResult = AddDeviceValue<DeviceEventsSearchResult>(nameof(CommonEventsSearchResult));
            CommonEventEntriesInUse = AddDeviceValue<uint>(nameof(CommonEventEntriesInUse));
            CommonEventEntriesCount = AddDeviceValue<uint>(nameof(CommonEventEntriesCount));

            IsPowerContractEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsPowerContractEventsToBeDownloaded));
            IsFirmwareEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsFirmwareEventsToBeDownloaded));
            IsSynchronizationEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsSynchronizationEventsToBeDownloaded));
            IsConfigurationEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsConfigurationEventsToBeDownloaded));
            IsDisconnectControlEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsDisconnectControlEventsToBeDownloaded));
            IsPowerFailuresEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsPowerFailuresEventsToBeDownloaded));
            IsQualityOfServiceEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsQualityOfServiceEventsToBeDownloaded));
            IsFraudEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsFraudEventsToBeDownloaded));
            IsDemandManagementEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsDemandManagementEventsToBeDownloaded));
            IsCommonEventsToBeDownloaded = AddDeviceValue<bool>(nameof(IsCommonEventsToBeDownloaded));

            TraceLoadProfilePeriod = AddDeviceValue<uint?>(nameof(TraceLoadProfilePeriod));

            LoadProfileObjectCount = AddDeviceValue<uint?>(nameof(LoadProfileObjectCount));

            IsBillingPeriodTotalizersToBeDownloaded = AddDeviceValue<bool>(nameof(IsBillingPeriodTotalizersToBeDownloaded));

            IsQuarterHourlyTracesToBeDownloaded = AddDeviceValue<bool>(nameof(IsQuarterHourlyTracesToBeDownloaded));

            PushSchedulerSettings1OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnClosedValve");
            PushSchedulerSettings2OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnClosedValve");
            PushSchedulerSettings3OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3nClosedValve");
            PushSchedulerSettings4OnClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnClosedValve");
            PushSetupRandomisationStartIntervalOnClosedValve = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnClosedValve");

            PushSchedulerSettings1OnOpenedAndClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnOpenedValve");
            PushSchedulerSettings2OnOpenedAndClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnOpenedValve");
            PushSchedulerSettings3OnOpenedAndClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnOpenedValve");
            PushSchedulerSettings4OnOpenedAndClosedValve = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnOpenedValve");
            PushSetupRandomisationStartIntervalOnOpenedAndClosedValve = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnOpenedValve");

            PushSchedulerSettings1OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnOrphanState");
            PushSchedulerSettings2OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnOrphanState");
            PushSchedulerSettings3OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnOrphanState");
            PushSchedulerSettings4OnOrphanState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnOrphanState");
            PushSetupRandomisationStartIntervalOnOrphanState = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnOrphanState");

            PushSchedulerSettings1OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnBillingState");
            PushSchedulerSettings2OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnBillingState");
            PushSchedulerSettings3OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnBillingState");
            PushSchedulerSettings4OnBillingState = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnBillingState");
            PushSetupRandomisationStartIntervalOnBillingState = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnBillingState");

            PushSchedulerSettings1OnScheduler1 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnScheduler1");
            PushSchedulerSettings2OnScheduler1 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnScheduler1");
            PushSchedulerSettings3OnScheduler1 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnScheduler1");
            PushSchedulerSettings4OnScheduler1 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnScheduler1");
            PushSetupRandomisationStartIntervalOnScheduler1 = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnScheduler1");

            PushSchedulerSettings1OnScheduler2 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnScheduler2");
            PushSchedulerSettings2OnScheduler2 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnScheduler2");
            PushSchedulerSettings3OnScheduler2 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnScheduler2");
            PushSchedulerSettings4OnScheduler2 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnScheduler2");
            PushSetupRandomisationStartIntervalOnScheduler2 = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnScheduler2");

            PushSchedulerSettings1OnScheduler3 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnScheduler3");
            PushSchedulerSettings2OnScheduler3 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnScheduler3");
            PushSchedulerSettings3OnScheduler3 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnScheduler3");
            PushSchedulerSettings4OnScheduler3 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnScheduler3");
            PushSetupRandomisationStartIntervalOnScheduler3 = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnScheduler3");

            PushSchedulerSettings1OnScheduler4 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings1OnScheduler4");
            PushSchedulerSettings2OnScheduler4 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings2OnScheduler4");
            PushSchedulerSettings3OnScheduler4 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings3OnScheduler4");
            PushSchedulerSettings4OnScheduler4 = AddDeviceValue<PushSchedulerExecutionTime>("PushSchedulerSettings4OnScheduler4");
            PushSetupRandomisationStartIntervalOnScheduler4 = AddDeviceValue<TimeSpan?>("PushSetupRandomisationStartIntervalOnScheduler4");

            NumberOfActivations = AddDeviceValue<uint>("NumberOfActivations");
            TotalTimeOfActivity = AddDeviceValue<uint>("TotalTimeOfActivity");
            NumberOfNetworkRegistrations = AddDeviceValue<uint>("NumberOfNetworkRegistrations");
            TotalTimeSpentInNetworkRegistration = AddDeviceValue<uint>("TotalTimeSpentInNetworkRegistration");
            NumberOfSentBytes = AddDeviceValue<uint>("NumberOfSentBytes");
            NumberOfReceivedBytes = AddDeviceValue<uint>("NumberOfReceivedBytes");
            NumberOfReceivedFirmwarePacket = AddDeviceValue<uint>("NumberOfReceivedFirmwarePacket");
            TotalTimeSpentInPaging = AddDeviceValue<uint>("TotalTimeSpentInPaging");
            TotalTimeSpentInDeepSleep = AddDeviceValue<uint>("TotalTimeSpentInDeepSleep");
            GsmStatusComTestDetailResult = AddDeviceValue<uint>("GsmStatusComTestDetailResult");

            Readings = new DeviceReadings();
            AdditionalReadings = new DeviceReadings();

            PP4NetworkStatus = AddDeviceValue<UniTSPP4NetworkStatusModeFlags>("PP4NetworkStatus");

            LteEcl = AddDeviceValue<int?>("LteEcl");
            LteQualityOfService = AddDeviceValue<LTEQualityOfService>("LteQualityOfService");

            InstantaneousVoltageCurrentDisplacementAngleL1 = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL1));
            InstantaneousVoltageCurrentDisplacementAngleL2 = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL2));
            InstantaneousVoltageCurrentDisplacementAngleL3 = AddDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL3));

            InstantaneousVoltageL1 = AddDeviceValue<double>(nameof(InstantaneousVoltageL1));
            InstantaneousVoltageL2 = AddDeviceValue<double>(nameof(InstantaneousVoltageL2));
            InstantaneousVoltageL3 = AddDeviceValue<double>(nameof(InstantaneousVoltageL3));

            InstantaneousCurrentL1 = AddDeviceValue<double>(nameof(InstantaneousCurrentL1));
            InstantaneousCurrentL2 = AddDeviceValue<double>(nameof(InstantaneousCurrentL2));
            InstantaneousCurrentL3 = AddDeviceValue<double>(nameof(InstantaneousCurrentL3));

            InstantaneousVoltageDisplacementAngleL3L1 = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL3L1));
            InstantaneousVoltageDisplacementAngleL3L2 = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL3L2));
            InstantaneousVoltageDisplacementAngleL2L1 = AddDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL2L1));

            SacCommunicationTestWithCommunicationParameterManualDelay = AddDeviceValue<ushort?>("SacCommunicationTestWithCommunicationParameterManualDelay");
            SacCommunicationTestWithCommunicationParameterManualPushIndex = AddDeviceValue<byte?>("SacCommunicationTestWithCommunicationParameterManualPushIndex");
            LogChannelsConfig = AddDeviceValue<LogChannelsConfig>("LogChannelsConfig");
            LogPeriod = AddDeviceValue<int?>("LogPeriod");
            LogChannelsCount = AddDeviceValue<int?>("LogChannelsCount");

            ElsterRawData = AddDeviceValue<string>(nameof(ElsterRawData));

            Historical = new DeviceHistoricalValues();

            NBIoTMode = AddDeviceValue<NBIoTMode>("NBIoTMode");
            CurrentPairingCommunicationModule = AddDeviceValue<PairingCommunicationModuleReading>("CurrentPairingCommunicationModule");
            PairingCommunicationModule = AddDeviceValue<PairingCommunicationModuleWriting>("PairingCommunicationModule");
            CommunicationPrioritySsmIcon250Lte = AddDeviceValue<CommunicationPriority>("CommunicationPrioritySsmIcon250Lte");

            AlarmLogbookEntriesInUse = AddDeviceValue<uint>("AlarmLogbookEntriesInUse");
            AlarmLogbookEntriesCount = AddDeviceValue<uint>("AlarmLogbookEntriesCount");

            RemoteCommunicationActivationDate = new DeviceLocalDateTime(this);

            Water = new WaterDeviceValues();

            PPNetworkStatus = AddDeviceValue<PPCommunicationStatus>(nameof(PPNetworkStatus));
            PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte = AddDeviceValue<PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte>(nameof(PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte));

            ProverPulsesNumber = AddDeviceValue<ushort>(nameof(ProverPulsesNumber));
            ProverPulseDuration = AddDeviceValue<ushort>(nameof(ProverPulseDuration));
        }

        public IDeviceValue<T> AddDeviceValue<T>(string propertyName)
        {
            IDeviceValue<T> dv = _values.AddDeviceValue<T>(propertyName);
            return dv;
        }

        public IDeviceValue this[string propertyName]
        {
            get
            {
                return _values.FirstOrDefault(x => x.PropertyName == propertyName);
            }
        }

        public IDeviceValues Acquire(IDeviceValues other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                LdnUIBoard.Acquire(other.LdnUIBoard);
                AssociatedMeterSerialNumber.Acquire(other.AssociatedMeterSerialNumber);
                DeviceClass.Acquire(other.DeviceClass);
                DeviceCode.Acquire(other.DeviceCode);

                Disco.Acquire(other.Disco);

                FirmwareUpdateModality.Acquire(other.FirmwareUpdateModality);
                FirmwareInitiatePreProtectedMessages.Acquire(other.FirmwareInitiatePreProtectedMessages);
                FirmwareImagePathFileName.Acquire(other.FirmwareImagePathFileName);
                FirmwareImageKDL.Acquire(other.FirmwareImageKDL);
                FirmwareImageHashTag.Acquire(other.FirmwareImageHashTag);
                FirmwareKeyC.Acquire(other.FirmwareKeyC);
                FirmwareOperation.Acquire(other.FirmwareOperation);

                Status.Acquire(other.Status);
                CurrentDiagnostics.Acquire(other.CurrentDiagnostics);
                ModemCurrentDiagnostics.Acquire(other.ModemCurrentDiagnostics);

                AlarmMask.Acquire(other.AlarmMask);

                LocalDateTime.Acquire(other.LocalDateTime);

                DaylightSavingsEnabled.Acquire(other.DaylightSavingsEnabled);
                TimeZone.Acquire(other.TimeZone);

                StartOfConventionalGasDay.Acquire(other.StartOfConventionalGasDay);

                IsSacCommunicationEnabled.Acquire(other.IsSacCommunicationEnabled);

                AwakeningTime1.Acquire(other.AwakeningTime1);
                AwakeningTime2.Acquire(other.AwakeningTime2);
                AwakeningTime3.Acquire(other.AwakeningTime3);
                AwakeningTime4.Acquire(other.AwakeningTime4);
                AwakeningTime5.Acquire(other.AwakeningTime5);
                AwakeningTimes = other.AwakeningTimes;
                WakeUpDurationMinutes.Acquire(other.WakeUpDurationMinutes);

                PM1RandomAwakeningTime.Acquire(other.PM1RandomAwakeningTime);

                Apn.Acquire(other.Apn);
                Apn2.Acquire(other.Apn2);
                Username.Acquire(other.Username);
                Username2.Acquire(other.Username2);
                Password.Acquire(other.Password);
                Password2.Acquire(other.Password2);

                PLMN.Acquire(other.PLMN);

                IPAddress.Acquire(other.IPAddress);
                Port.Acquire(other.Port);

                InternalIPAddress.Acquire(other.InternalIPAddress);
                InternalPort.Acquire(other.InternalPort);

                SimPin.Acquire(other.SimPin);
                SimPin2.Acquire(other.SimPin2);
                SimTelephoneNumber.Acquire(other.SimTelephoneNumber);
                SimTelephoneNumber2.Acquire(other.SimTelephoneNumber2);
                ICCIDEmbeddedSim.Acquire(other.ICCIDEmbeddedSim);
                ICCIDExternalSim.Acquire(other.ICCIDExternalSim);
                IsSimOnChip.Acquire(other.IsSimOnChip);

                Client1.Acquire(other.Client1);
                Client2.Acquire(other.Client2);

                InstantGSMSignalDB.Acquire(other.InstantGSMSignalDB);
                GSMSignal.Acquire(other.GSMSignal);
                PP3CellInfo.Acquire(other.PP3CellInfo);
                PM1NetworkStatus.Acquire(other.PM1NetworkStatus);
                MaxDurationMinutes.Acquire(other.MaxDurationMinutes);
                InterPacketDelay.Acquire(other.InterPacketDelay);

                GsmStatus.Acquire(other.GsmStatus);
                ModemNetworkStatus.Acquire(other.ModemNetworkStatus);
                ModemStatus.Acquire(other.ModemStatus);

                RFChannel.Acquire(other.RFChannel);

                PhysicalChannelInformationPlan.Acquire(other.PhysicalChannelInformationPlan);
                PhysicalChannelInformationPlan2.Acquire(other.PhysicalChannelInformationPlan2);
                PhysicalChannelInformationPlan3.Acquire(other.PhysicalChannelInformationPlan3);
                PhysicalChannelInformationPlan4.Acquire(other.PhysicalChannelInformationPlan4);
                PhysicalChannelInformationPlan5.Acquire(other.PhysicalChannelInformationPlan5);
                PhysicalChannelInformationPlan6.Acquire(other.PhysicalChannelInformationPlan6);

                PM1TransmittingERPower.Acquire(other.PM1TransmittingERPower);
                PM1TransmittingERPower2.Acquire(other.PM1TransmittingERPower2);
                PM1TransmittingERPower3.Acquire(other.PM1TransmittingERPower3);
                PM1TransmittingERPower4.Acquire(other.PM1TransmittingERPower4);
                PM1TransmittingERPower5.Acquire(other.PM1TransmittingERPower5);
                PM1TransmittingERPower6.Acquire(other.PM1TransmittingERPower6);

                PM1AffiliationModality.Acquire(other.PM1AffiliationModality);

                Battery0.Acquire(other.Battery0);
                Battery1.Acquire(other.Battery1);
                BatteryM1.Acquire(other.BatteryM1);
                BatteryM2.Acquire(other.BatteryM2);
                BatteryM3.Acquire(other.BatteryM3);
                BatteryM4.Acquire(other.BatteryM4);
                BatteryChangeSettings.Acquire(other.BatteryChangeSettings);
                BatteryPerc0.Acquire(other.BatteryPerc0);
                BatteryPerc1.Acquire(other.BatteryPerc1);

                VE.Acquire(other.VE);
                VME.Acquire(other.VME);
                QB.Acquire(other.QB);
                QM.Acquire(other.QM);
                VM.Acquire(other.VM);
                VB.Acquire(other.VB);
                AverageHourConvertedFlow.Acquire(other.AverageHourConvertedFlow);
                AverageHourNotConvertedFlow.Acquire(other.AverageHourNotConvertedFlow);
                AverageHourPressure.Acquire(other.AverageHourPressure);
                AverageHourTemperature.Acquire(other.AverageHourTemperature);
                CurrentPressure.Acquire(other.CurrentPressure);
                CurrentTemperature.Acquire(other.CurrentTemperature);

                ValveState.Acquire(other.ValveState);
                ValveControlState.Acquire(other.ValveControlState);
                ValveLastClosureCauseSsmIcon250Lte.Acquire(other.ValveLastClosureCauseSsmIcon250Lte);

                ValveClosedDueToCommunicationAbsenceForFewDays.Acquire(other.ValveClosedDueToCommunicationAbsenceForFewDays);
                ValveClosedDueToFewTamperingAttempts.Acquire(other.ValveClosedDueToFewTamperingAttempts);
                ValveClosedDueToBatteryLevelBelowDefinedValue.Acquire(other.ValveClosedDueToBatteryLevelBelowDefinedValue);
                ValveClosedDueToUnauthorizedBatteryChange.Acquire(other.ValveClosedDueToUnauthorizedBatteryChange);
                ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Acquire(other.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit);
                ValveClosedDueToMeasuringSystemFault.Acquire(other.ValveClosedDueToMeasuringSystemFault);
                ValveClosedDueToRemoteOrLocalCommand.Acquire(other.ValveClosedDueToRemoteOrLocalCommand);
                ValveClosedDueToExhaustedPasswordAttempts.Acquire(other.ValveClosedDueToExhaustedPasswordAttempts);
                ValveClosedDueToExhaustedOpenAttempsDuringLeak.Acquire(other.ValveClosedDueToExhaustedOpenAttempsDuringLeak);
                ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Acquire(other.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime);
                ValveNumberOfDaysWithoutCommsThreshold.Acquire(other.ValveNumberOfDaysWithoutCommsThreshold);
                ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Acquire(other.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold);
                ValveTamperingAttemptsThreshold.Acquire(other.ValveTamperingAttemptsThreshold);
                ValveMustBeClosedWhenCriticalBatteryLevel.Acquire(other.ValveMustBeClosedWhenCriticalBatteryLevel);
                ValveMustBeClosedWhenUnauthorizedBatteryChange.Acquire(other.ValveMustBeClosedWhenUnauthorizedBatteryChange);
                ValveMustBeClosedWhenTooLongBatteryChange.Acquire(other.ValveMustBeClosedWhenTooLongBatteryChange);
                ValveMustBeClosedWhenMeasuringSystemFault.Acquire(other.ValveMustBeClosedWhenMeasuringSystemFault);
                ValveCannotBeClosedOnSpecialDays.Acquire(other.ValveCannotBeClosedOnSpecialDays);
                ValveMustBeClosedWhenTamperingEvent.Acquire(other.ValveMustBeClosedWhenTamperingEvent);
                ValveMustBeClosedWhenOverflowEvent.Acquire(other.ValveMustBeClosedWhenOverflowEvent);
                ValveMustBeClosedWhenBackflowEvent.Acquire(other.ValveMustBeClosedWhenBackflowEvent);
                ValveMustBeClosedWhenBatteryLowEvent.Acquire(other.ValveMustBeClosedWhenBatteryLowEvent);
                ValvePINNeededForOpening.Acquire(other.ValvePINNeededForOpening);
                ValveEnablePin.Acquire(other.ValveEnablePin);
                ValveMandatoryTestOnLossInOpening.Acquire(other.ValveMandatoryTestOnLossInOpening);

                RemoteCommunicationActivationDate.Acquire(other.RemoteCommunicationActivationDate);

                LeakageTestDuration.Acquire(other.LeakageTestDuration);
                LeakageGasFlow.Acquire(other.LeakageGasFlow);

                EnergyLoadProfileCount.Acquire(other.EnergyLoadProfileCount);

                DailyLoadProfileInUse.Acquire(other.DailyLoadProfileInUse);
                DailyLoadProfileCount.Acquire(other.DailyLoadProfileCount);

                HourlyLoadProfileInUse.Acquire(other.HourlyLoadProfileInUse);
                HourlyLoadProfileCount.Acquire(other.HourlyLoadProfileCount);

                MetrologicalEventDownloadableRecords.Acquire(other.MetrologicalEventDownloadableRecords);
                MetrologicalEventLogbookEntriesCount.Acquire(other.MetrologicalEventLogbookEntriesCount);

                NonMetrologicalEventDownloadableRecords.Acquire(other.NonMetrologicalEventDownloadableRecords);
                EventLogbookEntriesCount.Acquire(other.EventLogbookEntriesCount);

                NotEnrolledDetectedListEntriesCount.Acquire(other.NotEnrolledDetectedListEntriesCount);
                NotEnrolledDetectedListDownloadableRecords.Acquire(other.NotEnrolledDetectedListDownloadableRecords);

                EnrolledDetectedListEntriesCount.Acquire(other.EnrolledDetectedListEntriesCount);
                EnrolledDetectedListDownloadableRecords.Acquire(other.EnrolledDetectedListDownloadableRecords);

                WhiteListDevicesDownloadableRecords.Acquire(other.WhiteListDevicesDownloadableRecords);
                WhiteListDevicesEntriesCount.Acquire(other.WhiteListDevicesEntriesCount);

                BlackListDevicesDownloadableRecords.Acquire(other.BlackListDevicesDownloadableRecords);
                BlackListDevicesEntriesCount.Acquire(other.BlackListDevicesEntriesCount);

                IsCurrentDiagnosticsToBeReset.Acquire(other.IsCurrentDiagnosticsToBeReset);
                IsMetrologicalEventToBeReset.Acquire(other.IsMetrologicalEventToBeReset);
                IsNonMetrologicalEventToBeReset.Acquire(other.IsNonMetrologicalEventToBeReset);
                IsNotEnrolledListToBeReset.Acquire(other.IsNotEnrolledListToBeReset);
                IsEnrolledListToBeReset.Acquire(other.IsEnrolledListToBeReset);
                IsWhiteListToBeReset.Acquire(other.IsWhiteListToBeReset);
                IsBlackListToBeReset.Acquire(other.IsBlackListToBeReset);

                IsDailyTotalizersToBeDownloaded.Acquire(other.IsDailyTotalizersToBeDownloaded);
                IsTotalizersReadingsToBeDownloaded.Acquire(other.IsTotalizersReadingsToBeDownloaded);
                IsMetrologicalEventsToBeDownloaded.Acquire(other.IsMetrologicalEventsToBeDownloaded);
                IsNonMetrologicalEventsToBeDownloaded.Acquire(other.IsNonMetrologicalEventsToBeDownloaded);
                IsAlarmEventsToBeDownloaded.Acquire(other.IsAlarmEventsToBeDownloaded);
                IsEarthquakeEventsToBeDownloaded.Acquire(other.IsEarthquakeEventsToBeDownloaded);
                IsNotEnrolledListToBeDownloaded.Acquire(other.IsNotEnrolledListToBeDownloaded);
                IsEnrolledListToBeDownloaded.Acquire(other.IsEnrolledListToBeDownloaded);
                IsWhiteListToBeDownloaded.Acquire(other.IsWhiteListToBeDownloaded);
                IsBlackListToBeDownloaded.Acquire(other.IsBlackListToBeDownloaded);
                IsLogSlave3ToBeDownloaded.Acquire(other.IsLogSlave3ToBeDownloaded);
                IsLogSlave4ToBeDownloaded.Acquire(other.IsLogSlave4ToBeDownloaded);
                IsLogSlave5ToBeDownloaded.Acquire(other.IsLogSlave5ToBeDownloaded);
                IsAlarmsDatabaseToBeDownloaded.Acquire(other.IsAlarmsDatabaseToBeDownloaded);
                IsEventsDatabaseToBeDownloaded.Acquire(other.IsEventsDatabaseToBeDownloaded);
                IsTraceHourPressureToBeDownloaded.Acquire(other.IsTraceHourPressureToBeDownloaded);
                IsTraceHourTemperatureToBeDownloaded.Acquire(other.IsTraceHourTemperatureToBeDownloaded);
                IsTraceHourNonConvertedFlowToBeDownloaded.Acquire(other.IsTraceHourNonConvertedFlowToBeDownloaded);
                IsTraceHourConvertedFlowToBeDownloaded.Acquire(other.IsTraceHourConvertedFlowToBeDownloaded);

                CloningOperations.Acquire(other.CloningOperations);
                CloneConfigurationMode.Acquire(other.CloneConfigurationMode);
                CloneFilePath.Acquire(other.CloneFilePath);

                IMSetupPermissions.Acquire(other.IMSetupPermissions);

                Enigma = other.Enigma;

                Janz = other.Janz;

                PulseWeightVM.Acquire(other.PulseWeightVM);
                AssociatedMeterSize.Acquire(other.AssociatedMeterSize);
                CO2CTR.Acquire(other.CO2CTR);
                H2CTR.Acquire(other.H2CTR);
                PCSCTR.Acquire(other.PCSCTR);
                DGasCTR.Acquire(other.DGasCTR);

                PushFrequency1.Acquire(other.PushFrequency1);
                PushFrequency2.Acquire(other.PushFrequency2);

                ImportedActiveEnergyTotalizer.Acquire(other.ImportedActiveEnergyTotalizer);
                DemandActiveEnergyImportScaler.Acquire(other.DemandActiveEnergyImportScaler);
                TotalActiveEnergyImportScaler.Acquire(other.TotalActiveEnergyImportScaler);
                MaxActiveEnergyImportScaler.Acquire(other.MaxActiveEnergyImportScaler);
                LoggedMaxDemand1.Acquire(other.LoggedMaxDemand1);
                LoggedMaxDemand2.Acquire(other.LoggedMaxDemand2);
                LoggedMaxDemand3.Acquire(other.LoggedMaxDemand3);
                LoggedMaxDemand4.Acquire(other.LoggedMaxDemand4);
                LoggedMaxDemand5.Acquire(other.LoggedMaxDemand5);
                LoggedMaxDemand6.Acquire(other.LoggedMaxDemand6);

                ExportedActiveEnergyTotalizer.Acquire(other.ExportedActiveEnergyTotalizer);
                ImportedApparentEnergyTotalizer.Acquire(other.ImportedApparentEnergyTotalizer);
                ExportedApparentEnergyTotalizer.Acquire(other.ExportedApparentEnergyTotalizer);
                ImportedReactiveEnergyTotalizer.Acquire(other.ImportedReactiveEnergyTotalizer);
                ExportedReactiveEnergyTotalizer.Acquire(other.ExportedReactiveEnergyTotalizer);
                ImportedReactiveInductiveEnergyTotalizer.Acquire(other.ImportedReactiveInductiveEnergyTotalizer);
                ImportedReactiveCapacitiveEnergyTotalizer.Acquire(other.ImportedReactiveCapacitiveEnergyTotalizer);
                ExportedReactiveInductiveEnergyTotalizer.Acquire(other.ExportedReactiveInductiveEnergyTotalizer);
                ExportedReactiveCapacitiveEnergyTotalizer.Acquire(other.ExportedReactiveCapacitiveEnergyTotalizer);

                ImportedApparentEnergyTotalizer.Acquire(other.ImportedApparentEnergyTotalizer);
                ExportedApparentEnergyTotalizer.Acquire(other.ExportedApparentEnergyTotalizer);
                ImportedReactiveEnergyTotalizer.Acquire(other.ImportedReactiveEnergyTotalizer);
                ExportedReactiveEnergyTotalizer.Acquire(other.ExportedReactiveEnergyTotalizer);
                ReactiveInductiveEnergyTotalizer.Acquire(other.ReactiveInductiveEnergyTotalizer);
                ReactiveCapacitiveEnergyTotalizer.Acquire(other.ReactiveCapacitiveEnergyTotalizer);
                ImportedActiveEnergyL1Totalizer.Acquire(other.ImportedActiveEnergyL1Totalizer);
                ImportedActiveEnergyL2Totalizer.Acquire(other.ImportedActiveEnergyL2Totalizer);
                ImportedActiveEnergyL3Totalizer.Acquire(other.ImportedActiveEnergyL3Totalizer);
                ExportedActiveEnergyL1Totalizer.Acquire(other.ExportedActiveEnergyL1Totalizer);
                ExportedActiveEnergyL2Totalizer.Acquire(other.ExportedActiveEnergyL2Totalizer);
                ExportedActiveEnergyL3Totalizer.Acquire(other.ExportedActiveEnergyL3Totalizer);

                ImportedActivePeakPower.Acquire(other.ImportedActivePeakPower);
                ExportedActivePeakPower.Acquire(other.ExportedActivePeakPower);

                InstantaneousActivePowerImport.Acquire(other.InstantaneousActivePowerImport);
                InstantaneousActivePowerExport.Acquire(other.InstantaneousActivePowerExport);
                DailyEnergySamples.Acquire(other.DailyEnergySamples);
                LastEnergyActiveImpSearch.Acquire(other.LastEnergyActiveImpSearch);
                LastEnergyActiveExpSearch.Acquire(other.LastEnergyActiveExpSearch);
                LastEnergyReactiveQISearch.Acquire(other.LastEnergyReactiveQISearch);
                LastEnergyReactiveQIISearch.Acquire(other.LastEnergyReactiveQIISearch);
                LastEnergyReactiveQIIISearch.Acquire(other.LastEnergyReactiveQIIISearch);
                LastEnergyReactiveQIVSearch.Acquire(other.LastEnergyReactiveQIVSearch);

                InstantaneousCurrent.Acquire(other.InstantaneousCurrent);
                InstantaneousVoltage.Acquire(other.InstantaneousVoltage);
                InstantaneousVoltageDisplacementAngle.Acquire(other.InstantaneousVoltageDisplacementAngle);
                InstantaneousVoltageCurrentDisplacementAngle.Acquire(other.InstantaneousVoltageCurrentDisplacementAngle);

                EventsLogbookEntriesInUse.Acquire(other.EventsLogbookEntriesInUse);
                EventsLogbookEntriesCount.Acquire(other.EventsLogbookEntriesCount);

                PowerContractEventsSearchResult.Acquire(other.PowerContractEventsSearchResult);
                PowerContractEventEntriesInUse.Acquire(other.PowerContractEventEntriesInUse);
                PowerContractEventEntriesCount.Acquire(other.PowerContractEventEntriesCount);

                FirmwareEventsSearchResult.Acquire(other.FirmwareEventsSearchResult);
                FirmwareEventEntriesInUse.Acquire(other.FirmwareEventEntriesInUse);
                FirmwareEventEntriesCount.Acquire(other.FirmwareEventEntriesCount);

                SynchronizationEventsSearchResult.Acquire(other.SynchronizationEventsSearchResult);
                SynchronizationEventEntriesInUse.Acquire(other.SynchronizationEventEntriesInUse);
                SynchronizationEventEntriesCount.Acquire(other.SynchronizationEventEntriesCount);

                ConfigurationEventsSearchResult.Acquire(other.ConfigurationEventsSearchResult);
                ConfigurationEventEntriesInUse.Acquire(other.ConfigurationEventEntriesInUse);
                ConfigurationEventEntriesCount.Acquire(other.ConfigurationEventEntriesCount);

                DisconnectControlEventsSearchResult.Acquire(other.DisconnectControlEventsSearchResult);
                DisconnectControlEventEntriesInUse.Acquire(other.DisconnectControlEventEntriesInUse);
                DisconnectControlEventEntriesCount.Acquire(other.DisconnectControlEventEntriesCount);

                PowerQualityEventsSearchResult.Acquire(other.PowerQualityEventsSearchResult);
                PowerQualityEventEntriesInUse.Acquire(other.PowerQualityEventEntriesInUse);
                PowerQualityEventEntriesCount.Acquire(other.PowerQualityEventEntriesCount);

                FinishedPowerQualityEventsSearchResult.Acquire(other.FinishedPowerQualityEventsSearchResult);
                FinishedPowerEventQualityEntriesInUse.Acquire(other.FinishedPowerEventQualityEntriesInUse);
                FinishedPowerEventQualityEntriesCount.Acquire(other.FinishedPowerEventQualityEntriesCount);

                FraudDetectionEventsSearchResult.Acquire(other.FraudDetectionEventsSearchResult);
                FraudDetectionEventEntriesInUse.Acquire(other.FraudDetectionEventEntriesInUse);
                FraudDetectionEventEntriesCount.Acquire(other.FraudDetectionEventEntriesCount);

                DemandManagementEventsSearchResult.Acquire(other.DemandManagementEventsSearchResult);
                DemandManagementEventEntriesInUse.Acquire(other.DemandManagementEventEntriesInUse);
                DemandManagementEventEntriesCount.Acquire(other.DemandManagementEventEntriesCount);

                CommonEventsSearchResult.Acquire(other.CommonEventsSearchResult);
                CommonEventEntriesInUse.Acquire(other.CommonEventEntriesInUse);
                CommonEventEntriesCount.Acquire(other.CommonEventEntriesCount);

                IsPowerContractEventsToBeDownloaded.Acquire(other.IsPowerContractEventsToBeDownloaded);
                IsFirmwareEventsToBeDownloaded.Acquire(other.IsFirmwareEventsToBeDownloaded);
                IsSynchronizationEventsToBeDownloaded.Acquire(other.IsSynchronizationEventsToBeDownloaded);
                IsConfigurationEventsToBeDownloaded.Acquire(other.IsConfigurationEventsToBeDownloaded);
                IsDisconnectControlEventsToBeDownloaded.Acquire(other.IsDisconnectControlEventsToBeDownloaded);
                IsPowerFailuresEventsToBeDownloaded.Acquire(other.IsPowerFailuresEventsToBeDownloaded);
                IsQualityOfServiceEventsToBeDownloaded.Acquire(other.IsQualityOfServiceEventsToBeDownloaded);
                IsFraudEventsToBeDownloaded.Acquire(other.IsFraudEventsToBeDownloaded);
                IsDemandManagementEventsToBeDownloaded.Acquire(other.IsDemandManagementEventsToBeDownloaded);
                IsCommonEventsToBeDownloaded.Acquire(other.IsCommonEventsToBeDownloaded);

                TraceLoadProfilePeriod.Acquire(other.TraceLoadProfilePeriod);

                LoadProfileObjectCount.Acquire(other.LoadProfileObjectCount);

                IsBillingPeriodTotalizersToBeDownloaded.Acquire(other.IsBillingPeriodTotalizersToBeDownloaded);
                IsQuarterHourlyTracesToBeDownloaded.Acquire(other.IsQuarterHourlyTracesToBeDownloaded);

                Readings.Acquire(other.Readings);
                AdditionalReadings.Acquire(other.AdditionalReadings);

                PP4NetworkStatus.Acquire(other.PP4NetworkStatus);

                LteEcl.Acquire(other.LteEcl);
                LteQualityOfService.Acquire(other.LteQualityOfService);

                InstantaneousVoltageL1.Acquire(other.InstantaneousVoltageL1);
                InstantaneousVoltageL2.Acquire(other.InstantaneousVoltageL2);
                InstantaneousVoltageL3.Acquire(other.InstantaneousVoltageL1);

                InstantaneousCurrentL1.Acquire(other.InstantaneousCurrentL1);
                InstantaneousCurrentL2.Acquire(other.InstantaneousCurrentL2);
                InstantaneousCurrentL3.Acquire(other.InstantaneousCurrentL3);

                InstantaneousVoltageCurrentDisplacementAngleL1.Acquire(other.InstantaneousVoltageCurrentDisplacementAngleL1);
                InstantaneousVoltageCurrentDisplacementAngleL2.Acquire(other.InstantaneousVoltageCurrentDisplacementAngleL2);
                InstantaneousVoltageCurrentDisplacementAngleL3.Acquire(other.InstantaneousVoltageCurrentDisplacementAngleL3);

                InstantaneousVoltageDisplacementAngleL3L1.Acquire(other.InstantaneousVoltageDisplacementAngleL3L1);
                InstantaneousVoltageDisplacementAngleL3L2.Acquire(other.InstantaneousVoltageDisplacementAngleL3L2);
                InstantaneousVoltageDisplacementAngleL2L1.Acquire(other.InstantaneousVoltageDisplacementAngleL2L1);

                SacCommunicationTestWithCommunicationParameterManualDelay.Acquire(other.SacCommunicationTestWithCommunicationParameterManualDelay);
                SacCommunicationTestWithCommunicationParameterManualPushIndex.Acquire(other.SacCommunicationTestWithCommunicationParameterManualPushIndex);

                LogChannelsConfig.Acquire(other.LogChannelsConfig);
                LogPeriod.Acquire(other.LogPeriod);
                LogChannelsCount.Acquire(other.LogChannelsCount);

                ElsterRawData.Acquire(other.ElsterRawData);

                Historical.Acquire(other.Historical);

                NBIoTMode.Acquire(other.NBIoTMode);
                CurrentPairingCommunicationModule.Acquire(other.CurrentPairingCommunicationModule);
                PairingCommunicationModule.Acquire(other.PairingCommunicationModule);
                CommunicationPrioritySsmIcon250Lte.Acquire(other.CommunicationPrioritySsmIcon250Lte);

                AlarmLogbookEntriesInUse.Acquire(other.AlarmLogbookEntriesInUse);
                AlarmLogbookEntriesCount.Acquire(other.AlarmLogbookEntriesCount);

                RemoteCommunicationActivationDate.Acquire(other.RemoteCommunicationActivationDate);

                Water.Acquire(other.Water);

                PPNetworkStatus.Acquire(other.PPNetworkStatus);
                PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte.Acquire(other.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte);

                ProverPulsesNumber.Acquire(other.ProverPulsesNumber);
                ProverPulseDuration.Acquire(other.ProverPulseDuration);
            }

            return this;
        }

        public new IDeviceValues Clear()
        {
            base.Clear();

            InitializeValues();

            return this;
        }

        public IEnumerator<IDeviceValue> GetEnumerator() => _values.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _values.GetEnumerator();

        public IDeviceValue<string> LdnUIBoard { get; protected set; }

        public IDeviceValue<string> DeviceClass { get; protected set; }

        public IDeviceValue<string> DeviceCode { get; protected set; }

        public IDeviceValue<string> Disco { get; protected set; }

        public IDeviceValue<DeviceAssociationKind> FirmwareUpdateModality { get; protected set; }

        public IDeviceValue<List<PreProtectedInfo>> FirmwareInitiatePreProtectedMessages { get; protected set; }
        public IDeviceValue<string> FirmwareImagePathFileName { get; protected set; }
        public IDeviceValue<byte[]> FirmwareImageKDL { get; protected set; }
        public IDeviceValue<byte[]> FirmwareImageHashTag { get; protected set; }
        public IDeviceValue<byte[]> FirmwareKeyC { get; protected set; }

        public IDeviceValue<FirmwareOperation> FirmwareOperation { get; protected set; }

        public static readonly ValueInfoPropertyChangedEventArgs StatusArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceValues>(x => x.Status, false);
        public IDeviceValue<DeviceStatus> Status { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> CurrentDiagnostics { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> DailyDiagnostics { get; protected set; }
        public IDeviceValue<CurrentDiagnosticsFlags> ModemCurrentDiagnostics { get; protected set; }
        public IDeviceValue<AlarmMaskFlags> AlarmMask { get; protected set; }

        public IDeviceValue<uint?> PLMN { get; protected set; }

        public IDeviceLocalDateTime LocalDateTime { get; protected set; }
        public IDeviceValue<string> DeviceLocalDate { get; protected set; }
        public IDeviceValue<string> DeviceLocalTime { get; protected set; }

        public IDeviceValue<bool> DaylightSavingsEnabled { get; protected set; }
        public IDeviceValue<KnownTimeZoneValue?> TimeZone { get; protected set; }
        public IDeviceValue<short> Deviation { get; set; }

        public IDeviceValue<TimeSpan?> StartOfConventionalGasDay { get; protected set; }

        public IDeviceValue<bool> IsSacCommunicationEnabled { get; protected set; }

        public IDeviceValue<TimeSpan?> AwakeningTime1 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime2 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime3 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime4 { get; protected set; }
        public IDeviceValue<TimeSpan?> AwakeningTime5 { get; protected set; }
        public IEnumerable<IDeviceValue<TimeSpan?>> AwakeningTimes { get; protected set; }
        public IDeviceValue<int?> WakeUpDurationMinutes { get; protected set; }

        public IDeviceValue<TimeSpan?> PM1RandomAwakeningTime { get; protected set; }

        public IDeviceValue<string> Apn { get; protected set; }

        public IDeviceValue<string> Apn2 { get; protected set; }

        public IDeviceValue<string> Username { get; protected set; }

        public IDeviceValue<string> Username2 { get; protected set; }

        public IDeviceValue<string> Password { get; protected set; }

        public IDeviceValue<string> Password2 { get; protected set; }

        public IDeviceValue<string> IPAddress { get; protected set; }

        public IDeviceValue<string> Port { get; protected set; }

        public IDeviceValue<string> InternalIPAddress { get; protected set; }

        public IDeviceValue<string> InternalPort { get; protected set; }

        public IDeviceValue<string> SimPin { get; protected set; }

        public IDeviceValue<string> SimPin2 { get; protected set; }

        public IDeviceValue<string> SimTelephoneNumber { get; protected set; }

        public IDeviceValue<string> SimTelephoneNumber2 { get; protected set; }

        public IDeviceValue<string> ICCIDEmbeddedSim { get; protected set; }

        public IDeviceValue<string> ICCIDExternalSim { get; protected set; }

        public IDeviceValue<bool> IsSimOnChip { get; protected set; }

        public IDeviceValue<RemoteClient> Client1 { get; protected set; }

        public IDeviceValue<RemoteClient> Client2 { get; protected set; }

        public IDeviceValue<double> InstantGSMSignalDB { get; protected set; }

        public IDeviceValue<short> GSMSignal { get; protected set; }

        public IDeviceValue<string> PP3CellInfo { get; protected set; }

        public IDeviceValue<UniTSPM1NetworkStatusModeFlags> PM1NetworkStatus { get; protected set; }

        public IDeviceValue<byte> MaxDurationMinutes { get; protected set; }

        public IDeviceValue<byte> InterPacketDelay { get; protected set; }

        public IDeviceValue<GsmStatus> GsmStatus { get; protected set; }

        public IDeviceValue<ModemNetworkStatus> ModemNetworkStatus { get; protected set; }

        public IDeviceValue<ModemStatus> ModemStatus { get; protected set; }

        public IDeviceValue<PhysicalChannel?> RFChannel { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan2 { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan3 { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan4 { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan5 { get; protected set; }

        public IDeviceValue<PhysicalChannelInformationPlan> PhysicalChannelInformationPlan6 { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower2 { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower3 { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower4 { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower5 { get; protected set; }

        public IDeviceValue<PM1PowerLevel> PM1TransmittingERPower6 { get; protected set; }

        public IDeviceValue<PM1AffiliationModality> PM1AffiliationModality { get; protected set; }

        public IDeviceValue<BatteryInfo> Battery0 { get; protected set; }

        public IDeviceValue<BatteryInfo> Battery1 { get; protected set; }

        public IDeviceValue<BatteryInfo> BatteryM1 { get; protected set; }

        public IDeviceValue<BatteryInfo> BatteryM2 { get; protected set; }

        public IDeviceValue<BatteryInfo> BatteryM3 { get; protected set; }

        public IDeviceValue<BatteryInfo> BatteryM4 { get; protected set; }

        public IDeviceValue<BatteryChangeSettings> BatteryChangeSettings { get; protected set; }

        public IDeviceValue<int?> BatteryPerc0 { get; protected set; }

        public IDeviceValue<int?> BatteryPerc1 { get; protected set; }

        public IDeviceValue<double> VE { get; protected set; }

        public IDeviceValue<double> VME { get; protected set; }

        public IDeviceValue<double> QB { get; protected set; }

        public IDeviceValue<double> QM { get; protected set; }

        public IDeviceValue<double> VM { get; protected set; }

        public IDeviceValue<double> VB { get; protected set; }

        public IDeviceValue<double> AverageHourConvertedFlow { get; protected set; }

        public IDeviceValue<double> AverageHourNotConvertedFlow { get; protected set; }

        public IDeviceValue<double> AverageHourPressure { get; protected set; }

        public IDeviceValue<double> AverageHourTemperature { get; protected set; }

        public IDeviceValue<double> CurrentPressure { get; protected set; }

        public IDeviceValue<double> CurrentTemperature { get; protected set; }

        public IDeviceValue<double> MinimumPressureThreshold { get; protected set; }

        public IDeviceValue<double> MaximumPressureThreshold { get; protected set; }

        public IDeviceValue<double> LowPressureThreshold { get; protected set; }

        public IDeviceValue<double> HighPressureThreshold { get; protected set; }

        public IDeviceValue<double> MaximumFlowrateThreshold { get; protected set; }

        public IDeviceValue<double> HighFlowrateThreshold { get; protected set; }

        public IDeviceValue<bool> ValveState { get; protected set; }

        public IDeviceValue<ValveControlStateValue?> ValveControlState { get; protected set; }

        public IDeviceValue<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes> ValveLastClosureCauseSsmIcon250Lte { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToCommunicationAbsenceForFewDays { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToFewTamperingAttempts { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToBatteryLevelBelowDefinedValue { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToUnauthorizedBatteryChange { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToMeasuringSystemFault { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToRemoteOrLocalCommand { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToExhaustedPasswordAttempts { get; protected set; }

        public IDeviceValue<bool> ValveClosedDueToExhaustedOpenAttempsDuringLeak { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenCommAbsenceForAConfigurableTime { get; protected set; }

        public IDeviceValue<ushort?> ValveNumberOfDaysWithoutCommsThreshold { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenTamperingAttemptsAboveThreshold { get; protected set; }

        public IDeviceValue<uint?> ValveTamperingAttemptsThreshold { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenCriticalBatteryLevel { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenUnauthorizedBatteryChange { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenTooLongBatteryChange { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenMeasuringSystemFault { get; protected set; }

        public IDeviceValue<bool> ValveCannotBeClosedOnSpecialDays { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenTamperingEvent { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenOverflowEvent { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenBackflowEvent { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenBatteryLowEvent { get; protected set; }

        public IDeviceValue<bool> ValvePINNeededForOpening { get; protected set; }

        public IDeviceValue<string> ValveEnablePin { get; protected set; }

        public IDeviceValue<bool> ValveMandatoryTestOnLossInOpening { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenEnableLeakageTestAndFail { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenPressureIsOutOfRange { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenGasTemperatureIsOutOfRange { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenAirDetectedIntoGasPipe { get; protected set; }

        public IDeviceValue<bool> ValveMustBeClosedWhenEarthquakeIsDetected { get; protected set; }

        public IDeviceValue<bool> ValveMustBeCloseWhenPowerRestoredAfterInterruption { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte01 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte02 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte03 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte04 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte05 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte08 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte12 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte13 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte18 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte19 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte20 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte25 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte26 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte27 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte28 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte31 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte66 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte72 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte73 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandCatMLte85 { get; protected set; }


        public IDeviceValue<bool> SetCommunicationBandNBIoTLte01 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte02 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte03 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte04 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte05 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte08 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte12 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte13 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte18 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte19 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte20 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte25 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte28 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte31 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte66 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte71 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte72 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte73 { get; protected set; }

        public IDeviceValue<bool> SetCommunicationBandNBIoTLte85 { get; protected set; }

        public IDeviceValue<ushort?> LeakageTestDuration { get; protected set; }

        public IDeviceValue<ushort?> LeakageGasFlow { get; protected set; }

        public IDeviceValue<uint> EnergyLoadProfileCount { get; protected set; }

        public IDeviceValue<uint> DailyLoadProfileInUse { get; protected set; }

        public IDeviceValue<uint> DailyLoadProfileCount { get; protected set; }

        public IDeviceValue<uint> HourlyLoadProfileInUse { get; protected set; }

        public IDeviceValue<uint> HourlyLoadProfileCount { get; protected set; }

        public IDeviceValue<uint> MetrologicalEventDownloadableRecords { get; protected set; }

        public IDeviceValue<uint> MetrologicalEventLogbookEntriesCount { get; protected set; }

        public IDeviceValue<uint> NonMetrologicalEventDownloadableRecords { get; protected set; }

        public IDeviceValue<uint> EventLogbookEntriesCount { get; protected set; }

        public IDeviceValue<List<DeviceDetectionSearchResult>> NotEnrolledDetectedDevicesSearchResults { get; protected set; }

        public IDeviceValue<uint> NotEnrolledDetectedListDownloadableRecords { get; protected set; }

        public IDeviceValue<uint> NotEnrolledDetectedListEntriesCount { get; protected set; }

        public IDeviceValue<List<DeviceDetectionSearchResult>> EnrolledDetectedDevicesSearchResults { get; protected set; }

        public IDeviceValue<uint> EnrolledDetectedListDownloadableRecords { get; protected set; }

        public IDeviceValue<uint> EnrolledDetectedListEntriesCount { get; protected set; }

        public IDeviceValue<List<DeviceDetectionSearchResult>> WhiteListDetectedDevicesSearchResults { get; protected set; }

        public IDeviceValue<uint> WhiteListDevicesDownloadableRecords { get; protected set; }

        public IDeviceValue<uint> WhiteListDevicesEntriesCount { get; protected set; }

        public IDeviceValue<List<DeviceDetectionSearchResult>> BlackListDetectedDevicesSearchResults { get; protected set; }

        public IDeviceValue<uint> BlackListDevicesDownloadableRecords { get; protected set; }

        public IDeviceValue<uint> BlackListDevicesEntriesCount { get; protected set; }

        public IDeviceValue<bool> IsCurrentDiagnosticsToBeReset { get; protected set; }

        public IDeviceValue<bool> IsMetrologicalEventToBeReset { get; protected set; }

        public IDeviceValue<bool> IsNonMetrologicalEventToBeReset { get; protected set; }

        public IDeviceValue<bool> IsNotEnrolledListToBeReset { get; protected set; }

        public IDeviceValue<bool> IsEnrolledListToBeReset { get; protected set; }

        public IDeviceValue<bool> IsWhiteListToBeReset { get; protected set; }

        public IDeviceValue<bool> IsBlackListToBeReset { get; protected set; }

        public IDeviceValue<bool> IsDailyTotalizersToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsTotalizersReadingsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsBillingPeriodTotalizersToBeDownloaded { get; protected set; }

        public IDeviceValue<DeviceMeasuresSearchResult> BillingProfileSearchResult { get; protected set; }

        public IDeviceValue<bool> IsQuarterHourlyTracesToBeDownloaded { get; protected set; }

        public IDeviceValue<DeviceMeasuresSearchResult> TraceEnergySearchResult { get; protected set; }

        public IDeviceValue<DeviceMeasuresSearchResult> DailyEnergySamples { get; protected set; }

        public IDeviceValue<bool> IsMetrologicalEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsNonMetrologicalEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsAlarmEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsEarthquakeEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsNotEnrolledListToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsEnrolledListToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsWhiteListToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsBlackListToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsLogSlave3ToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsLogSlave4ToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsLogSlave5ToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsAlarmsDatabaseToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsEventsDatabaseToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsTraceHourPressureToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsTraceHourTemperatureToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsTraceHourNonConvertedFlowToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsTraceHourConvertedFlowToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsPowerContractEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsFirmwareEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsSynchronizationEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsConfigurationEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsDisconnectControlEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsPowerFailuresEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsQualityOfServiceEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsFraudEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsDemandManagementEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<bool> IsCommonEventsToBeDownloaded { get; protected set; }

        public IDeviceValue<List<DeviceOperationKind>> CloningOperations { get; protected set; }

        public IDeviceValue<CloneConfigurationMode> CloneConfigurationMode { get; protected set; }

        public IDeviceValue<string> CloneFilePath { get; protected set; }

        public IDeviceValue<DLMSIMSetupInfo> IMSetupPermissions { get; protected set; }

        public IDeviceValue<bool> DatabaseResetAllowed { get; protected set; }

        public IDeviceValue<bool> SetsAndActionsAllowed { get; protected set; }

        public IEnigmaDeviceValues Enigma { get; protected set; }

        public IJanzDeviceValues Janz { get; protected set; }

        public IDeviceValue<float> PulseWeightVM { get; protected set; }

        public IDeviceValue<Calibro> AssociatedMeterSize { get; protected set; }

        public IDeviceValue<float> CO2CTR { get; protected set; }

        public IDeviceValue<float> H2CTR { get; protected set; }

        public IDeviceValue<float> PCSCTR { get; protected set; }

        public IDeviceValue<float> DGasCTR { get; protected set; }

        public IDeviceValue<uint?> PushFrequency1 { get; protected set; }

        public IDeviceValue<uint?> PushFrequency2 { get; protected set; }

        public IDeviceValue<double> ImportedActiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<sbyte> DemandActiveEnergyImportScaler { get; protected set; }

        public IDeviceValue<sbyte> TotalActiveEnergyImportScaler { get; protected set; }

        public IDeviceValue<sbyte> MaxActiveEnergyImportScaler { get; protected set; }

        public IDeviceValue<double> ExportedActiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ImportedApparentEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ExportedApparentEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ImportedReactiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ExportedReactiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ImportedReactiveInductiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ImportedReactiveCapacitiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ExportedReactiveInductiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ExportedReactiveCapacitiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ReactiveInductiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ReactiveCapacitiveEnergyTotalizer { get; protected set; }

        public IDeviceValue<double> ImportedActiveEnergyL1Totalizer { get; protected set; }

        public IDeviceValue<double> ImportedActiveEnergyL2Totalizer { get; protected set; }

        public IDeviceValue<double> ImportedActiveEnergyL3Totalizer { get; protected set; }

        public IDeviceValue<double> ExportedActiveEnergyL1Totalizer { get; protected set; }

        public IDeviceValue<double> ExportedActiveEnergyL2Totalizer { get; protected set; }

        public IDeviceValue<double> ExportedActiveEnergyL3Totalizer { get; protected set; }

        public IDeviceValue<double> InstantaneousPowerFactorL1 { get; protected set; }
        public IDeviceValue<double> InstantaneousPowerFactorL2 { get; protected set; }
        public IDeviceValue<double> InstantaneousPowerFactorL3 { get; protected set; }
        public IDeviceValue<double> InstantaneousPowerFactor { get; protected set; }

        public IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand1 { get; protected set; }
        public IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand2 { get; protected set; }
        public IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand3 { get; protected set; }
        public IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand4 { get; protected set; }
        public IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand5 { get; protected set; }
        public IDeviceValue<Tuple<ulong, ulong?>> LoggedMaxDemand6 { get; protected set; }

        public IDeviceValue<double> VoltageCurrentDisplacementL1 { get; protected set; }
        public IDeviceValue<double> VoltageCurrentDisplacementL2 { get; protected set; }
        public IDeviceValue<double> VoltageCurrentDisplacementL3 { get; protected set; }

        public IDeviceValue<double> ImportedActivePeakPower { get; protected set; }
        public IDeviceValue<double> ExportedActivePeakPower { get; protected set; }

        public IDeviceValue<double> InstantaneousActivePowerImport { get; protected set; }
        public IDeviceValue<double> InstantaneousActivePowerExport { get; protected set; }

        public IDeviceValue<double> InstantaneousCurrent { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltage { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageDisplacementAngle { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngle { get; protected set; }

        public IDeviceValue<DeviceMeasuresSearchResult> LastEnergyActiveImpSearch { get; protected set; }
        public IDeviceValue<DeviceMeasuresSearchResult> LastEnergyActiveExpSearch { get; protected set; }
        public IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQISearch { get; protected set; }
        public IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQIISearch { get; protected set; }
        public IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQIIISearch { get; protected set; }
        public IDeviceValue<DeviceMeasuresSearchResult> LastEnergyReactiveQIVSearch { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> EventsLogbookSearchResult { get; protected set; }

        public IDeviceValue<uint> EventsLogbookEntriesInUse { get; protected set; }

        public IDeviceValue<uint> EventsLogbookEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> PowerContractEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> PowerContractEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> PowerContractEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> FirmwareEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> FirmwareEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> FirmwareEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> SynchronizationEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> SynchronizationEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> SynchronizationEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> ConfigurationEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> ConfigurationEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> ConfigurationEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> DisconnectControlEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> DisconnectControlEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> DisconnectControlEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> PowerQualityEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> PowerQualityEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> PowerQualityEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> FinishedPowerQualityEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> FinishedPowerEventQualityEntriesInUse { get; protected set; }

        public IDeviceValue<uint> FinishedPowerEventQualityEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> FraudDetectionEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> FraudDetectionEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> FraudDetectionEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> DemandManagementEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> DemandManagementEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> DemandManagementEventEntriesCount { get; protected set; }

        public IDeviceValue<DeviceEventsSearchResult> CommonEventsSearchResult { get; protected set; }

        public IDeviceValue<uint> CommonEventEntriesInUse { get; protected set; }

        public IDeviceValue<uint> CommonEventEntriesCount { get; protected set; }

        public IDeviceValue<uint?> TraceLoadProfilePeriod { get; protected set; }

        public IDeviceValue<uint?> LoadProfileObjectCount { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnClosedValve { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnClosedValve { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnOpenedAndClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnOpenedAndClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnOpenedAndClosedValve { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnOpenedAndClosedValve { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnOpenedAndClosedValve { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnOrphanState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnOrphanState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnOrphanState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnOrphanState { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnOrphanState { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnBillingState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnBillingState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnBillingState { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnBillingState { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnBillingState { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler1 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler1 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler1 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler1 { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler1 { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler2 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler2 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler2 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler2 { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler2 { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler3 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler3 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler3 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler3 { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler3 { get; protected set; }

        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings1OnScheduler4 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings2OnScheduler4 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings3OnScheduler4 { get; protected set; }
        public IDeviceValue<PushSchedulerExecutionTime> PushSchedulerSettings4OnScheduler4 { get; protected set; }
        public IDeviceValue<TimeSpan?> PushSetupRandomisationStartIntervalOnScheduler4 { get; protected set; }

        public IDeviceValue<uint> NumberOfActivations { get; protected set; }
        public IDeviceValue<uint> TotalTimeOfActivity { get; protected set; }
        public IDeviceValue<uint> NumberOfNetworkRegistrations { get; protected set; }
        public IDeviceValue<uint> TotalTimeSpentInNetworkRegistration { get; protected set; }
        public IDeviceValue<uint> NumberOfSentBytes { get; protected set; }
        public IDeviceValue<uint> NumberOfReceivedBytes { get; protected set; }
        public IDeviceValue<uint> NumberOfReceivedFirmwarePacket { get; protected set; }
        public IDeviceValue<uint> TotalTimeSpentInPaging { get; protected set; }
        public IDeviceValue<uint> TotalTimeSpentInDeepSleep { get; protected set; }
        public IDeviceValue<uint> GsmStatusComTestDetailResult { get; protected set; }

        public IDeviceValue<UniTSPP4NetworkStatusModeFlags> PP4NetworkStatus { get; protected set; }

        public IDeviceValue<int?> LteEcl { get; protected set; }
        public IDeviceValue<LTEQualityOfService> LteQualityOfService { get; protected set; }

        public IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngleL1 { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngleL2 { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageCurrentDisplacementAngleL3 { get; protected set; }

        public IDeviceValue<double> InstantaneousVoltageL2 { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageL1 { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageL3 { get; protected set; }

        public IDeviceValue<double> InstantaneousCurrentL1 { get; protected set; }
        public IDeviceValue<double> InstantaneousCurrentL2 { get; protected set; }
        public IDeviceValue<double> InstantaneousCurrentL3 { get; protected set; }

        public IDeviceValue<double> InstantaneousVoltageDisplacementAngleL3L1 { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageDisplacementAngleL3L2 { get; protected set; }
        public IDeviceValue<double> InstantaneousVoltageDisplacementAngleL2L1 { get; protected set; }

        public IDeviceValue<ushort?> SacCommunicationTestWithCommunicationParameterManualDelay { get; protected set; }
        public IDeviceValue<byte?> SacCommunicationTestWithCommunicationParameterManualPushIndex { get; protected set; }

        public IDeviceValue<LogChannelsConfig> LogChannelsConfig { get; protected set; }
        public IDeviceValue<int?> LogPeriod { get; protected set; }
        public IDeviceValue<int?> LogChannelsCount { get; protected set; }

        public IDeviceValue<string> ElsterRawData { get; set; }

        public IDeviceHistoricalValues Historical { get; set; }

        public IDeviceValue<NBIoTMode> NBIoTMode { get; set; }
        public IDeviceValue<PairingCommunicationModuleReading> CurrentPairingCommunicationModule { get; set; }
        public IDeviceValue<PairingCommunicationModuleWriting> PairingCommunicationModule { get; set; }
        public IDeviceValue<CommunicationPriority> CommunicationPrioritySsmIcon250Lte { get; set; }

        public IDeviceValue<uint> AlarmLogbookEntriesInUse { get; set; }
        public IDeviceValue<uint> AlarmLogbookEntriesCount { get; set; }

        public IDeviceLocalDateTime RemoteCommunicationActivationDate { get; protected set; }

        public WaterDeviceValues Water { get; protected set; }

        public IDeviceValue<PPCommunicationStatus> PPNetworkStatus { get; protected set; }
        public IDeviceValue<PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte> PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte { get; protected set; }

        public IDeviceValue<ushort> ProverPulsesNumber { get; protected set; }

        public IDeviceValue<ushort> ProverPulseDuration { get; protected set; }
    }
}