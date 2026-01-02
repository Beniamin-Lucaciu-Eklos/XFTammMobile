using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.SoftwareOptions;
using TammMobile.Core.UIHelpers;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices
{
    public class DeviceModel : IDeviceModel
    {
        protected const ushort DefaultFrameCounterShift = 0;
        protected const int DefaultWakeUpDurationMinutes = 30;
        protected const double GMEDefaultLongOperationResponseTimeout = 2;

        protected readonly List<TammDeviceFieldModelParam> _supportedParams = new List<TammDeviceFieldModelParam>();
        protected readonly List<UIModelParamInfo> _supportedUIParams = new List<UIModelParamInfo>();
        protected readonly List<SequenceModelParam> _supportedSequenceParams = new List<SequenceModelParam>();
        protected readonly List<DeviceActivityCode> _supportedActivityCodes = new List<DeviceActivityCode>();
        protected readonly List<Calibro> _calibri = new List<Calibro>();
        protected readonly List<CcaCiaAssociations> _ccaCiaAssociations = new List<CcaCiaAssociations>();
        protected readonly List<string> _deviceModules = new List<string>();
        protected readonly List<string> _manufacturers = new List<string>();
        public string _swFeature { get; protected set; }

        public DeviceModel()
            : this(MdmServiceKind.Undefined,
                   TMManufacturer.UNDEFINED,
                   DeviceModelKind.Undefined,
                   TammMobileDeviceKind.Unknown,
                   DeviceModelVersionKind.Undefined,
                   TammMobileDeviceProtocolKind.Undefined,
                   ProtocolVersion.UNDEFINED,
                   null,
                   CommunicationProfile.Undefined,
                   null,
                   null,
                   null,
                   null,
                   null,
                   null,
                   null)
        {
        }

        public DeviceModel(MdmServiceKind service,
                            TMManufacturer manufacturerDescription,
                            DeviceModelKind modelKind,
                            TammMobileDeviceKind deviceKind,
                            TammMobileDeviceProtocolKind protocol,
                            ProtocolVersion protocolVersion,
                            IEnumerable<MdmSecurityKeyKind> mandatoryItems,
                            CommunicationProfile commProfile,
                            IEnumerable<TammDeviceFieldModelParam> supportedParams,
                            IEnumerable<UIModelParamInfo> supportedUIParams,
                            IEnumerable<SequenceModelParam> supportedSequenceParams,
                            IEnumerable<DeviceActivityCode> supportedActivityCodes,
                            string swFeature,
                            IEnumerable<Calibro> calibri,                            
                             params string[] manufacturers)
            : this(service, manufacturerDescription, modelKind, deviceKind, DeviceModelVersionKind.Undefined, protocol, protocolVersion, mandatoryItems, commProfile, supportedParams, supportedUIParams, supportedSequenceParams, supportedActivityCodes, swFeature, calibri, null, manufacturers)
        {
        }

        public DeviceModel(MdmServiceKind service,
                           TMManufacturer manufacturerDescription,
                           DeviceModelKind modelKind,
                           TammMobileDeviceKind deviceKind,
                           DeviceModelVersionKind modelVersion,
                           TammMobileDeviceProtocolKind protocol,
                           ProtocolVersion protocolVersion,
                           IEnumerable<MdmSecurityKeyKind> mandatoryItems,
                           CommunicationProfile commProfile,
                           IEnumerable<TammDeviceFieldModelParam> supportedParams,
                           IEnumerable<UIModelParamInfo> supportedUIParams,
                           IEnumerable<SequenceModelParam> supportedSequenceParams,
                           IEnumerable<DeviceActivityCode> supportedActivityCodes,
                           string swFeature,
                           IEnumerable<Calibro> calibri,
                           IEnumerable<CcaCiaAssociations> ccaCiaAssociations,
                           params string[] manufacturers)
        {

            CommParameters = new DeviceModelCommunicationParameters();
            Clear();

            Service = service;
            Kind = modelKind;
            Protocol = protocol;
            ProtocolVersion = protocolVersion;
            SecurityKeysKindMandatoryItems = new List<MdmSecurityKeyKind>();
            UseDefaultSecurityKeysOnly = false;

            SupportsVersioning = false;
            SupportsShortName = false;

            DeviceKind = deviceKind;
            ModelVersion = modelVersion;

            CommProfile = commProfile;

            MeasurementSystem = DeviceMeasurementSystem.International;

            ManufacturerDescription = manufacturerDescription;

            if (supportedParams?.Count() > 0)
                _supportedParams.AddRange(supportedParams);

            if (supportedUIParams?.Count() > 0)
                _supportedUIParams.AddRange(supportedUIParams);

            if (supportedSequenceParams?.Count() > 0)
                _supportedSequenceParams.AddRange(supportedSequenceParams);

            if (supportedActivityCodes?.Count() > 0)
                _supportedActivityCodes.AddRange(supportedActivityCodes);

            _swFeature = swFeature;

            if (calibri?.Count() > 0)
                _calibri.AddRange(calibri);

            if (ccaCiaAssociations?.Count() > 0)
                _ccaCiaAssociations.AddRange(ccaCiaAssociations);

            if (manufacturers?.Count() > 0)
                _manufacturers.AddRange(manufacturers);

            Description = Resources.ResourcesHelper.GetLocalizedDBDescription(modelKind);
            Code = modelKind.GetDbValue();
            HesProtocolCode = modelKind.GetHesProtocolCode();
        }

        public IDeviceModel Clear()
        {
            Code = null;
            Description = null;
            HesProtocolCode = null;

            //Manufacturer = null;
            ManufacturerDescription = TMManufacturer.UNDEFINED;

            Service = MdmServiceKind.Undefined;
            Kind = DeviceModelKind.Undefined;
            DeviceKind = TammMobileDeviceKind.Unknown;
            ModelVersion = DeviceModelVersionKind.Undefined;

            Protocol = TammMobileDeviceProtocolKind.Undefined;
            ProtocolVersion = ProtocolVersion.UNDEFINED;
            SecurityKeysKindMandatoryItems = new List<MdmSecurityKeyKind>();
            UseDefaultSecurityKeysOnly = false;
            SupportsVersioning = false;
            SupportsShortName = false;

            CommProfile = CommunicationProfile.Undefined;

            MeasurementSystem = DeviceMeasurementSystem.International;

            CommParameters.Clear();

            FrameCounterShift = DefaultFrameCounterShift;

            _supportedParams.Clear();
            _supportedUIParams.Clear();
            _supportedSequenceParams.Clear();
            _supportedActivityCodes.Clear();
            _calibri.Clear();
            _ccaCiaAssociations.Clear();
            _deviceModules.Clear();
            _manufacturers.Clear();

            OperationMap = TMEmptyDeviceOperationMap.Instance;

            MetrologicalLogbookProfileEntriesMaxCount = 0;
            MetrologicalLogbookMaxEntriesPerRequest = 0;

            EventLogbookProfileEntriesMaxCount = 0;
            EventLogbookMaxEntriesPerRequest = 0;

            DailyLoadProfileEntriesMaxCount = 0;
            DailyLoadProfileMaxEntriesPerRequest = 0;

            HourlyLoadProfileMaxEntriesPerRequest = 0;

            PM1LogbookProfileMaxEntriesPerRequest = 0;

            NotEnrolledDetectedLogbookProfileEntriesMaxCount = 0;

            EnrolledDetectedLogbookProfileEntriesMaxCount = 0;

            WhiteListLogbookProfileEntriesMaxCount = 0;

            BlackListLogbookProfileEntriesMaxCount = 0;

            ManufacturerID = null;
            User0 = null;
            User0Password = null;
            User0PasswordTypeId = char.MinValue;
            KeyGarante = null;
            KeyC = null;
            KeyT = null;
            Type = null;
            Version = null;
            MajorVersion = null;
            MinorVersion = null;
            WakeUpDurationMinutes = DefaultWakeUpDurationMinutes;

            LeakageTestMinDurationSec = null;
            LeakageTestMaxDurationSec = null;
            LeakageTestMinFlowLh = null;
            LeakageTestMaxFlowLh = null;

            MinimumPasswordLegth = 0;
            MaximumPasswordLegth = 0;

            DefaultScaler = 0.001d;
            VolumeFractionDigits = null;
            VolumeIntegerDigits = null;

            PrimaryBatteryInitialCapacity = null;
            SecondaryBatteryInitialCapacity = null;

            SacManualCommunicationDefaultDelay = 0;
            SacManualCommunicationDefaultPushIndex = 0;

            _swFeature = null;

            return this;
        }

        public IDeviceModel Acquire(IDeviceModel other)
        {
            if (other is not null && other != this)
            {
                Service = other.Service;
                Kind = other.Kind;
                DeviceKind = other.DeviceKind;
                Description = other.Description;
                ModelVersion = other.ModelVersion;
                Protocol = other.Protocol;
                ProtocolVersion = other.ProtocolVersion;

                SecurityKeysKindMandatoryItems = new List<MdmSecurityKeyKind>();
                if (other.SecurityKeysKindMandatoryItems?.Count > 0)
                {
                    SecurityKeysKindMandatoryItems.AddRange(other.SecurityKeysKindMandatoryItems);
                }

                UseDefaultSecurityKeysOnly = other.UseDefaultSecurityKeysOnly;

                SupportsVersioning = other.SupportsVersioning;
                SupportsShortName = other.SupportsShortName;
                CommProfile = other.CommProfile;
                MeasurementSystem = other.MeasurementSystem;
                FrameCounterShift = other.FrameCounterShift;
                CommParameters.Acquire(other.CommParameters);
                Type = other.Type;
                Version = other.Version;
                MajorVersion = other.MajorVersion;
                MinorVersion = other.MinorVersion;

                _supportedParams.Clear();
                _supportedParams.AddRange(other.ModelParams);

                _supportedUIParams.Clear();
                _supportedUIParams.AddRange(other.SupportedUIModelParams);

                _supportedSequenceParams.Clear();
                _supportedSequenceParams.AddRange(other.SupportedSequenceModelParams);

                _supportedActivityCodes.Clear();
                _supportedActivityCodes.AddRange(other.SupportedActivityCodes);

                _calibri.Clear();
                _calibri.AddRange(other.Calibri);

                _ccaCiaAssociations.Clear();
                _ccaCiaAssociations.AddRange(other.CcaCiaAssociations);

                _deviceModules.Clear();
                _deviceModules.AddRange(other.DeviceModules);

                _manufacturers.Clear();
                _manufacturers.AddRange(other.Manufacturers);

                OperationMap = other.OperationMap;

                LeakageTestMinDurationSec = other.LeakageTestMinDurationSec;
                LeakageTestMaxDurationSec = other.LeakageTestMaxDurationSec;
                LeakageTestMinFlowLh = other.LeakageTestMinFlowLh;
                LeakageTestMaxFlowLh = other.LeakageTestMaxFlowLh;

                MetrologicalLogbookProfileEntriesMaxCount = other.MetrologicalLogbookProfileEntriesMaxCount;
                MetrologicalLogbookMaxEntriesPerRequest = other.MetrologicalLogbookMaxEntriesPerRequest;

                EventLogbookProfileEntriesMaxCount = other.EventLogbookProfileEntriesMaxCount;
                EventLogbookMaxEntriesPerRequest = other.EventLogbookMaxEntriesPerRequest;

                DailyLoadProfileEntriesMaxCount = other.DailyLoadProfileEntriesMaxCount;
                DailyLoadProfileMaxEntriesPerRequest = other.DailyLoadProfileMaxEntriesPerRequest;

                HourlyLoadProfileMaxEntriesPerRequest = other.HourlyLoadProfileMaxEntriesPerRequest;

                AlarmLogbookProfileEntriesMaxCount = other.AlarmLogbookProfileEntriesMaxCount;
                AlarmLogbookMaxEntriesPerRequest = other.AlarmLogbookMaxEntriesPerRequest;

                PM1LogbookProfileMaxEntriesPerRequest = other.PM1LogbookProfileMaxEntriesPerRequest;

                WakeUpDurationMinutes = other.WakeUpDurationMinutes;

                ManufacturerID = other.ManufacturerID;
                User0 = other.User0;
                User0Password = other.User0Password;
                User0PasswordTypeId = other.User0PasswordTypeId;
                KeyGarante = other.KeyGarante;
                KeyC = other.KeyC;
                KeyT = other.KeyT;
                MinimumPasswordLegth = other.MinimumPasswordLegth;
                MaximumPasswordLegth = other.MaximumPasswordLegth;

                ManufacturerDescription = other.ManufacturerDescription;

                DefaultScaler = other.DefaultScaler;
                VolumeFractionDigits = other.VolumeFractionDigits;
                VolumeIntegerDigits = other.VolumeIntegerDigits;

                PrimaryBatteryInitialCapacity = other.PrimaryBatteryInitialCapacity;
                SecondaryBatteryInitialCapacity = other.SecondaryBatteryInitialCapacity;

                SacManualCommunicationDefaultDelay = other.SacManualCommunicationDefaultDelay;
                SacManualCommunicationDefaultPushIndex = other.SacManualCommunicationDefaultPushIndex;

                HesProtocolCode = other.HesProtocolCode;

                _swFeature = other.SwFeature;
            }

            return this;
        }

        public IDeviceModel Clone() => new DeviceModel().Acquire(this);

        public DeviceModel UseType(string value) { Type = value; return this; }

        public DeviceModel UseVersion(string value) { Version = value; return this; }

        public DeviceModel UseMetrologicalLogbookProfileEntriesMaxCount(int value) { MetrologicalLogbookProfileEntriesMaxCount = value; return this; }

        public DeviceModel UseMetrologicalLogbookMaxEntriesPerRequest(int value) { MetrologicalLogbookMaxEntriesPerRequest = value; return this; }

        public DeviceModel UseEventLogbookProfileEntriesMaxCount(int value) { EventLogbookProfileEntriesMaxCount = value; return this; }

        public DeviceModel UseEventLogbookMaxEntriesPerRequest(int value) { EventLogbookMaxEntriesPerRequest = value; return this; }

        public DeviceModel UseDailyLoadProfileEntriesMaxCount(int value) { DailyLoadProfileEntriesMaxCount = value; return this; }

        public DeviceModel UseDailyLoadProfileMaxEntriesPerRequest(int value) { DailyLoadProfileMaxEntriesPerRequest = value; return this; }

        public DeviceModel UseHourlyLoadProfileMaxEntriesPerRequest(int value) { HourlyLoadProfileMaxEntriesPerRequest = value; return this; }

        public DeviceModel UseAlarmLogbookProfileEntriesMaxCount(int value) { AlarmLogbookProfileEntriesMaxCount = value; return this; }

        public DeviceModel UseAlarmLogbookMaxEntriesPerRequest(int value) { AlarmLogbookMaxEntriesPerRequest = value; return this; }

        protected void RemoveUIModelParam(UIModelParam uiMp)
        {
            var item = _supportedUIParams.Find(x => x.UIParam == uiMp);
            if (item is not null)
                _supportedUIParams.Remove(item);
        }

        public string Code { get; protected set; }

        public string Description { get; protected set; }

        public string HesProtocolCode { get; protected set; }

        public string Manufacturer { get; set; }

        public DeviceModelVersionKind ModelVersion { get; set; }

        public bool IsDefined { get { return Kind != DeviceModelKind.Undefined; } }

        public TammMobileDeviceProtocolKind Protocol { get; set; }

        public ProtocolVersion ProtocolVersion { get; set; }

        public List<MdmSecurityKeyKind> SecurityKeysKindMandatoryItems { get; set; }

        public bool UseDefaultSecurityKeysOnly { get; set; }

        public bool SupportsVersioning { get; set; }

        public bool SupportsShortName { get; set; }

        public DeviceModelKind Kind { get; protected set; }

        public MdmServiceKind Service { get; protected set; }

        public TammMobileDeviceKind DeviceKind { get; protected set; }

        public CommunicationProfile CommProfile { get; protected set; }

        public DeviceMeasurementSystem MeasurementSystem { get; protected set; }

        public DeviceModelCommunicationParameters CommParameters { get; }

        public ushort FrameCounterShift { get; protected set; }

        public DeviceOperationMap OperationMap { get; protected set; }

        public int MetrologicalLogbookProfileEntriesMaxCount { get; protected set; }

        public int MetrologicalLogbookMaxEntriesPerRequest { get; protected set; }

        public int EventLogbookProfileEntriesMaxCount { get; protected set; }

        public int EventLogbookMaxEntriesPerRequest { get; protected set; }

        public int DailyLoadProfileEntriesMaxCount { get; protected set; }

        public int DailyLoadProfileMaxEntriesPerRequest { get; protected set; }

        public int HourlyLoadProfileMaxEntriesPerRequest { get; protected set; }

        public int AlarmLogbookProfileEntriesMaxCount { get; protected set; }

        public int AlarmLogbookMaxEntriesPerRequest { get; protected set; }

        public int PM1LogbookProfileMaxEntriesPerRequest { get; protected set; }

        public int NotEnrolledDetectedLogbookProfileEntriesMaxCount { get; protected set; }

        public int EnrolledDetectedLogbookProfileEntriesMaxCount { get; protected set; }

        public int WhiteListLogbookProfileEntriesMaxCount { get; protected set; }

        public int BlackListLogbookProfileEntriesMaxCount { get; protected set; }

        public string ManufacturerID { get; set; }

        public string User0 { get; protected set; }

        public string User0Password { get; protected set; }

        public char User0PasswordTypeId { get; protected set; }

        public int MinimumPasswordLegth { get; protected set; }

        public int MaximumPasswordLegth { get; protected set; }

        public string KeyGarante { get; protected set; }

        public string KeyC { get; protected set; }

        public string KeyT { get; protected set; }

        public IEnumerable<string> DeviceModules => _deviceModules;

        public DeviceModel AddDeviceModule(string deviceModule) { _deviceModules.Add(deviceModule); return this; }

        public DeviceModel UseWakeUpDurationMinutes(int? value) { WakeUpDurationMinutes = value; return this; }

        public DeviceModel UseAfterConnectionDelay(TimeSpan value) { CommParameters.AfterConnectionDelay = value; return this; }

        public DeviceModel UseAfterWritingDelay(TimeSpan value) { CommParameters.AfterWritingDelay = value; return this; }

        public DeviceModel UseAfterReadingDelay(TimeSpan value) { CommParameters.AfterReadingDelay = value; return this; }

        public DeviceModel UseCommunicationTestAfterWritingDelaySecs(int value) { CommParameters.CommunicationTestAfterWritingDelaySecs = value; return this; }

        public DeviceModel UseKeepAlive(TimeSpan interval, TimeSpan exclusiveAccessDelay, TimeSpan schedulerMaxExecutionTime, int? maxJobExecutionCount = null, int? maxFailedJobRetries = null)
        {
            CommParameters.KeepCommDeviceAlive = true;
            CommParameters.CommDeviceAliveKeeperJobInterval = interval;
            CommParameters.CommDeviceAliveKeeperExclusiveAccessDelay = exclusiveAccessDelay;
            CommParameters.CommDeviceAliveKeeperMaxExecutionTime = schedulerMaxExecutionTime;
            CommParameters.CommDeviceAliveKeeperMaxJobExecutionCount = maxJobExecutionCount;
            CommParameters.CommDeviceAliveKeeperMaxFailedJobRetries = maxFailedJobRetries;

            return this;
        }

        public DeviceModel ConfigureNfcConnection(TimeSpan openTimeout, TimeSpan responseTimeout, int retries)
        {
            CommParameters.NfcConnectionOpenTimeout = openTimeout;
            CommParameters.NfcConnectionResponseTimeout = responseTimeout;
            CommParameters.NfcConnectionRetries = retries;

            return this;
        }

        public IEnumerable<string> Manufacturers => _manufacturers;

        public string Type { get; protected set; }

        public string Version { get; protected set; }

        public string MajorVersion { get; set; }
        public string MinorVersion { get; set; }

        public int? WakeUpDurationMinutes { get; protected set; }

        public int WakeUpDurationMinutesOrDefault
        {
            get
            {
                int duration = WakeUpDurationMinutes ?? DefaultWakeUpDurationMinutes;
                return duration;
            }
        }

        public int? LeakageTestMinDurationSec { get; protected set; }

        public int? LeakageTestMaxDurationSec { get; protected set; }

        public int? LeakageTestMinFlowLh { get; protected set; }

        public int? LeakageTestMaxFlowLh { get; protected set; }

        public TMManufacturer ManufacturerDescription { get; protected set; }

        public double DefaultScaler { get; set; }

        public int? VolumeFractionDigits { get; protected set; }

        public int? VolumeIntegerDigits { get; protected set; }

        public virtual int? PrimaryBatteryInitialCapacity { get; set; }
        public virtual int? SecondaryBatteryInitialCapacity { get; set; }

        public ushort SacManualCommunicationDefaultDelay { get; protected set; }
        public byte SacManualCommunicationDefaultPushIndex { get; protected set; }

        public void Attach(DeviceOperationMap operationMap)
        {
            OperationMap = operationMap;
        }

        public IEnumerable<TammDeviceFieldModelParam> ModelParams => _supportedParams;

        public IEnumerable<UIModelParamInfo> SupportedUIModelParams => _supportedUIParams;

        public IEnumerable<SequenceModelParam> SupportedSequenceModelParams => _supportedSequenceParams;

        public IEnumerable<DeviceActivityCode> SupportedActivityCodes => _supportedActivityCodes;

        public IEnumerable<Calibro> Calibri => _calibri;

        public IEnumerable<CcaCiaAssociations> CcaCiaAssociations => _ccaCiaAssociations;

        public bool Supports(TammDeviceFieldModelParam mp)
        {
            return _supportedParams.Contains(mp);
        }

        public bool Supports(UIModelParam uiMP)
        {
            return Supports(uiMP, ModelParamMode.ReadWrite);
        }

        public bool Supports(UIModelParam uiMP, ModelParamMode mode)
        {
            return _supportedUIParams.FirstOrDefault(x => x.UIParam == uiMP)?.SupportsMode(mode) ?? false;
        }

        public bool Supports(SequenceModelParam seqMP)
        {
            return _supportedSequenceParams.Contains(seqMP);
        }

        public bool Supports(DeviceOperationKind operationType)
        {
            return OperationMap.IsOperationSupported(operationType, this);
        }

        private bool Supports(DeviceActivityCode activityCode)
        {
            return _supportedActivityCodes.Contains(activityCode);
        }

        public bool Supports(DeviceActivityCode activityCode, string companyId, ITMSoftwareOptionsService softwareSettings)
        {
            if (!Supports(activityCode))
                return false;

            bool isAuthorized;
            bool isGDMDLMS = DeviceKind == TammMobileDeviceKind.GdM && Protocol == TammMobileDeviceProtocolKind.Dlms;
            bool isGDMCTR = DeviceKind == TammMobileDeviceKind.GdM && Protocol == TammMobileDeviceProtocolKind.Ctr;
            bool isGDMIEC21 = DeviceKind == TammMobileDeviceKind.GdM && Protocol == TammMobileDeviceProtocolKind.Iec;
            bool isPP = CommProfile == CommunicationProfile.Gprs;
            bool isPM = CommProfile == CommunicationProfile.RF;
            bool isNBIoT = CommProfile == CommunicationProfile.NBIoT;
            bool isTNVDevice = DeviceModules.Where(x => x == MdmSwSettingConstants.TammMobileModuleCodeForTerranovaDevice).Count() > 0;

            switch (activityCode)
            {
                case DeviceActivityCode.CrossCall:
                case DeviceActivityCode.VolumesAlignment:
                    {
                        isAuthorized = DeviceKind == TammMobileDeviceKind.Gateway
                                        || DeviceKind == TammMobileDeviceKind.DataLogger
                                        || (isGDMDLMS
                                            && isPP
                                            && DeviceModules
                                              .Where(x => x == MdmSwSettingConstants.TammMobileModuleCodeForPP4Device)
                                              .Count() > 0
                                            && softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForPP4Device))

                                        || (isGDMDLMS
                                              && isPM
                                              && DeviceModules
                                                 .Where(x => x == MdmSwSettingConstants.TammMobileModuleCodeForPM1Device)
                                                 .Count() > 0
                                              && softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForPM1Device))

                                          //TMBL TODO DIB not found
                                          //|| (isGDMDLMS
                                          //      && isNBIoT
                                          //      && DeviceModules
                                          //         .Where(x => x == MdmSwSettingConstants.DIB)
                                          //         .Count() > 0
                                          //      && CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                          //              .Where(x => x == MdmSwSettingConstants.DIB)
                                          //              .Count() > 0)

                                          || (isGDMDLMS
                                              && DeviceModules
                                                  .Where(x => (x == MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device || x == MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device))
                                                  .Count() > 0
                                              && (softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG6ToG40Device)
                                                    || softwareSettings.IsEnabled(companyId, MdmSwSettingConstants.TammMobileModuleCodeForDlmsFromG40Device)))

                                          || isGDMCTR
                                          || isGDMIEC21
                                          || isTNVDevice;
                        break;
                    }

                default:
                    isAuthorized = true;
                    break;
            }

            return isAuthorized;
        }

        public bool SupportsActivityCode(DeviceActivityCode activityCode)
        {
            return _supportedActivityCodes.Contains(activityCode);
        }

        public string SwFeature => _swFeature;

        public bool IsAuthorized(string companyId, IEnumerable<string> swFeatures, ITMSoftwareOptionsService swSettings)
        {
            bool mustApplyUIProfiling = SoftwareFeaturesHelper.IsProfilingEnabled(companyId, swSettings);

            if (!mustApplyUIProfiling)
                return true;

            if (SwFeature.IsNullOrEmpty())
                return true;

            return swFeatures?.Contains(SwFeature) ?? false;
        }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Kind), Kind)
                        .AddIf(() => nameof(ModelVersion), ModelVersion)
                        .AddIf(() => nameof(Protocol), Protocol)
                        .AddIf(() => nameof(CommProfile), CommProfile)
                        .AddIf(() => nameof(ManufacturerID), ManufacturerID)
                        .AddIf(() => nameof(Type), Type)
                        .AddIf(() => nameof(Version), Version);
        }
    }
}