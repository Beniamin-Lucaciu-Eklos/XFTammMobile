using System.Collections.Generic;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices
{
    public interface IDeviceModel : ITrnAcquireService<IDeviceModel>, ITrnClearService<IDeviceModel>, ITrnCloneService<IDeviceModel>
    {
        string Code { get; }

        string Description { get; }

        string HesProtocolCode { get; }

        string Manufacturer { get; set; }

        TMManufacturer ManufacturerDescription { get; }

        MdmServiceKind Service { get; }

        DeviceModelKind Kind { get; }
        TammMobileDeviceKind DeviceKind { get; }

        DeviceModelVersionKind ModelVersion { get; }

        bool SupportsVersioning { get; }

        bool SupportsShortName { get; }

        bool IsDefined { get; }

        TammMobileDeviceProtocolKind Protocol { get; set; }

        ProtocolVersion ProtocolVersion { get; set; }

        List<MdmSecurityKeyKind> SecurityKeysKindMandatoryItems { get; set; }

        bool UseDefaultSecurityKeysOnly { get; set; }

        CommunicationProfile CommProfile { get; }

        DeviceMeasurementSystem MeasurementSystem { get; }

        ushort FrameCounterShift { get; }

        DeviceModelCommunicationParameters CommParameters { get; }

        IEnumerable<TammDeviceFieldModelParam> ModelParams { get; }
        IEnumerable<UIModelParamInfo> SupportedUIModelParams { get; }
        IEnumerable<SequenceModelParam> SupportedSequenceModelParams { get; }
        IEnumerable<DeviceActivityCode> SupportedActivityCodes { get; }
        IEnumerable<CcaCiaAssociations> CcaCiaAssociations { get; }

        IEnumerable<Calibro> Calibri { get; }

        bool Supports(TammDeviceFieldModelParam mp);

        bool Supports(UIModelParam uiMP);
        bool Supports(UIModelParam uiMP, ModelParamMode mode);

        bool Supports(SequenceModelParam seqMP);

        bool Supports(DeviceOperationKind operationType);

        bool Supports(DeviceActivityCode code, string companyId, ITMSoftwareOptionsService softwareOptions);

        DeviceOperationMap OperationMap { get; }
        void Attach(DeviceOperationMap operationMap);
        int MetrologicalLogbookProfileEntriesMaxCount { get; }
        int MetrologicalLogbookMaxEntriesPerRequest { get; }

        int EventLogbookProfileEntriesMaxCount { get; }
        int EventLogbookMaxEntriesPerRequest { get; }

        int DailyLoadProfileEntriesMaxCount { get; }
        int DailyLoadProfileMaxEntriesPerRequest { get; }

        int HourlyLoadProfileMaxEntriesPerRequest { get; }

        int AlarmLogbookProfileEntriesMaxCount { get; }
        int AlarmLogbookMaxEntriesPerRequest { get; }

        int PM1LogbookProfileMaxEntriesPerRequest { get; }

        int NotEnrolledDetectedLogbookProfileEntriesMaxCount { get; }
        int EnrolledDetectedLogbookProfileEntriesMaxCount { get; }
        int WhiteListLogbookProfileEntriesMaxCount { get; }
        int BlackListLogbookProfileEntriesMaxCount { get; }

        string ManufacturerID { get; set; }
        string User0 { get; }
        string User0Password { get; }
        char User0PasswordTypeId { get; }
        string KeyGarante { get; }
        string KeyC { get; }
        string KeyT { get; }
        int MinimumPasswordLegth { get; }
        int MaximumPasswordLegth { get; }
        IEnumerable<string> DeviceModules { get; }
        IEnumerable<string> Manufacturers { get; }
        string Type { get; }
        string Version { get; }
        string MajorVersion { get; set; }
        string MinorVersion { get; set; }
        int? WakeUpDurationMinutes { get; }
        int WakeUpDurationMinutesOrDefault { get; }

        int? LeakageTestMinDurationSec { get; }
        int? LeakageTestMaxDurationSec { get; }
        int? LeakageTestMinFlowLh { get; }
        int? LeakageTestMaxFlowLh { get; }

        double DefaultScaler { get; set; }
        int? VolumeFractionDigits { get; }
        int? VolumeIntegerDigits { get; }

        int? PrimaryBatteryInitialCapacity { get; }
        int? SecondaryBatteryInitialCapacity { get; }

        ushort SacManualCommunicationDefaultDelay { get; }
        byte SacManualCommunicationDefaultPushIndex { get; }

        bool SupportsActivityCode(DeviceActivityCode activityCode);

        string SwFeature { get; }

        bool IsAuthorized(string companyId, IEnumerable<string> swFeatures, ITMSoftwareOptionsService softwareSettings);
    }
}
