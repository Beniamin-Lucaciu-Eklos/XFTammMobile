using TammMobile.Contracts.IValue;
using TammMobile.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;
using TammMobile.Contracts.Comm.Layers;
using System.IO.Ports;
using TammMobile.Contracts.MDMServiceAMMReference;
using TammMobile.Contracts.Attributes;

namespace TammMobile.Contracts.Devices
{
    public enum Manufacturer
    {
        [DBValue("UNDEFINED")]
        UNDEFINED,
        [DBValue("SAMGAS")]
        SAMGAS,
        [DBValue("FIORENTINI")]
        FIORENTINI,
        [DBValue("DIGICOM")]
        DIGICOM,
        [DBValue("AEM")]
        AEM,
        [DBValue("ITRON")]
        ITRON,
        [DBValue("METERITALIA")]
        METERITALIA,
        [DBValue("METERSIT")]
        METERSIT,
        [DBValue("CW")]
        CEWE,
        [DBValue("TIESSE")]
        TIESSE,
        [DBValue("ELGAS")]
        ELGAS,
        [DBValue("LANDISGYR")]
        LANDISGYR,
        [DBValue("CPLCONCORDIA")]
        CPLCONCORDIA,
        [DBValue("TECNOSYSTEM")]
        TECNOSYSTEM,
        [DBValue("MENOWATT")]
        MENOWATT,
        [DBValue("FAST")]
        FAST,
        [DBValue("METRIX")]
        METRIX,
        [DBValue("SACOFGAS")]
        SACOFGAS,
        [DBValue("TERRANOVA")]
        TERRANOVA,
        [DBValue("HPMETER")]
        HPMETER,
        [DBValue("JANZ")]
        JANZ,
    }

    public enum DeviceModelNames
    {
        [DBValue("UNDEFINED"), WSValue("UNDEFINED")]
        UNDEFINED,
        [DBValue("DIGICOM_GATEWAY"), WSValue("DIGICOM_GW")]
        DIGICOM_GATEWAY,
        [DBValue("TIESSE_GATEWAY"), WSValue("TIESSE_GW")]
        TIESSE_GATEWAY,
        [DBValue("SAMGAS_RSE_GSM"), WSValue("SAMGAS_RSE_GSM")]
        SAMGAS_RSE_GSM,
        [DBValue("SAMGAS_RSE_169"), WSValue("SAMGAS_RSE_169")]
        SAMGAS_RSE_169,
        [DBValue("LANDISGYR_169"), WSValue("LANDISGYR_169")]
        LANDISGYR_169,
        [DBValue("FIORENTINI_EXPLORER_MINI"), WSValue("FIORENTINI_EXPLORER")]
        FIORENTINI_EXPLORER_MINI,
        [DBValue("FIORENTINI_EXPLORER_MINIDL"), WSValue("")]
        FIORENTINI_EXPLORER_MINIDL,
        [DBValue("FIORENTINI_EXPLORER_MINIEVCD"), WSValue("")]
        FIORENTINI_EXPLORER_MINIEVCD,
        [DBValue("FIORENTINI_HM"), WSValue("FIORENTINI_HM")]
        FIORENTINI_HM,
        [DBValue("FIORENTINI_EXPLORER_PLUS"), WSValue("FIORENTINI_EXPLORER")]
        FIORENTINI_EXPLORER_PLUS,
        [DBValue("TECNOSYSTEM_CUBO"), WSValue("")]
        TECNOSYSTEM_CUBO,
        [DBValue("METERITALIA_ECOR4"), WSValue("CPL_ECOR")]
        METERITALIA_ECOR4,
        [DBValue("METERITALIA_ECOR3"), WSValue("CPL_ECOR")]
        METERITALIA_ECOR3,
        [DBValue("METERITALIA_ECOR3_9600"), WSValue("CPL_ECOR")]
        METERITALIA_ECOR3_9600,
        [DBValue("METERITALIA_ECOR3_19200"), WSValue("CPL_ECOR")]
        METERITALIA_ECOR3_19200,
        [DBValue("METERITALIA_ECOR3_38400"), WSValue("CPL_ECOR")]
        METERITALIA_ECOR3_38400,
        [DBValue("MENOWATT_GATEWAY"), WSValue("MENOWATT_GW")]
        MENOWATT_GATEWAY,
        [DBValue("FAST_GENIUS"), WSValue("FAST")]
        FAST_GENIUS,
        [DBValue("CPL_CONCORDIA_EGX"), WSValue("CPL_EG")]
        CPL_CONCORDIA_EGX,
        [DBValue("ELGAS_PICO_ELCOR_G16"), WSValue("ELGAS_PICOELCOR")]
        ELGAS_PICO_ELCOR_G16,
        [DBValue("CPL_CONCORDIA_F4"), WSValue("CPLCONCORDIA_F4")]
        CPL_CONCORDIA_F4,
        [DBValue("METERSIT_DOMUSNEXT_169_IEC"), WSValue("METERSIT_169")]
        METERSIT_DOMUSNEXT_169_IEC,
        [DBValue("METERSIT_DOMUSNEXT_GSM_IEC"), WSValue("METERSIT")]
        METERSIT_DOMUSNEXT_GSM_IEC,
        [DBValue("CEWE_PROMETER"), WSValue("CEWE_PROMETER")]
        CEWE_PROMETER,
        [DBValue("TECNOSYSTEM_PITAGORA"), WSValue("TECNOSYSTEM_PITAGORA")]
        TECNOSYSTEM_PITAGORA,
        [DBValue("ITRON_GALLUS_CELL"), WSValue("ITRON_GALLUS")]
        ITRON_GALLUS_CELL,
        [DBValue("ITRON_RF1_SVG"), WSValue("ITRON_GALLUS")]
        ITRON_RF1_SVG,
        [DBValue("TERRANOVA_169"), WSValue("TERRANOVA_169")]
        TERRANOVA_169,
        [DBValue("TERRANOVA_GATEWAY"), WSValue("TERRANOVA_GATEWAY")]
        TERRANOVA_GATEWAY,
        [DBValue("SAMGAS_RSE_NBIOT"), WSValue("SAMGAS_RSE_NBIOT")]
        SAMGAS_RSE_NBIOT,
        [DBValue("TECNOSYSTEM_DRONE_KOMPACT"), WSValue("TECNOSYSTEM_DRONE_KOMPACT")]
        TECNOSYSTEM_DRONE_KOMPACT,
        [DBValue("TECNOSYSTEM_NEXT"), WSValue("TECNOSYSTEM_NEXT")]
        TECNOSYSTEM_NEXT,
        [DBValue("FIORENTINI_EXPLORER_ZERO"), WSValue("FIORENTINI_EXPLORER")]
        FIORENTINI_EXPLORER_ZERO,
        [DBValue("HPMETER_GSM"), WSValue("HPMITALIA_GSM")]
        HPMETER_GSM,
        [DBValue("AEMEUS2169"), WSValue("AEMEUS2169")]
        AEMEUS2169,
        [DBValue("AEMEUS169"), WSValue("AEMEUS169")]
        AEMEUS169,
        [DBValue("AEMEUSGSM"), WSValue("AEMEUSGSM")]
        AEMEUSGSM,
        [DBValue("CEWE_PROMETER_V1"), WSValue("CEWE_PROMETER_V1")]
        CEWE_PROMETER_V1,
        [DBValue("CEWE_PROMETER_V2"), WSValue("CEWE_PROMETER_V2")]
        CEWE_PROMETER_V2,
        [DBValue("CPL_CONCORDIA_Ecor3"), WSValue("CPL_CONCORDIA_Ecor3")]
        CPL_CONCORDIA_Ecor3,
        [DBValue("Itron_Galluss_VGR1"), WSValue("Itron_Galluss_VGR1")]
        Itron_Galluss_VGR1,
        [DBValue("Itron_Galluss_VGR2"), WSValue("Itron_Galluss_VGR2")]
        Itron_Galluss_VGR2,
        [DBValue("METERITALIA_EG4EF4_169"), WSValue("METERITALIA_F4_169")]
        METERITALIA_EG4EF4_169,
        [DBValue("METERITALIA_EG4EF4_GSM"), WSValue("METERITALIA_F4_UNITS")]
        METERITALIA_EG4EF4_GSM,
        [DBValue("Metrix_MX3000"), WSValue("Metrix_MX3000")]
        Metrix_MX3000,
        [DBValue("SacofgasPh"), WSValue("SacofgasPh")]
        SacofgasPh,
        [DBValue("JANZ_C3801R4LRF_NBIOT"), WSValue("JANZ_NBIOT")]
        JANZ_C3801R4LRF_NBIOT,
        [DBValue("JANZ_B2801R2R4LRF_NBIOT"), WSValue("JANZ_NBIOT")]
        JANZ_B2801R2R4LRF_NBIOT,
    }

    public enum DeviceModelVersions
    {
        UNDEFINED,
        DIGICOM,
        FW301,
        FW302,
        FW500OrLatest,
        FW400,
        FW401,
        FW402,
        FW601OrLatest,
    }

    public enum DeviceService
    {
        [DBValue("")]
        Undefined,
        [DBValue("G")]
        Gas,
        [DBValue("E")]
        Electric,
        [DBValue("W")]
        Water,
        [DBValue("C")]
        Cathodic
    }

    public interface IDeviceModel : IClearable, ITakingValues<IDeviceModel>
    {
        DeviceModelNames Name { get; }
        DeviceModelVersions ModelVersion { get; }
        bool IsUndefined { get; }

        PROTValues Protocol { get; set; }
        ProtocolVersions ProtocolVersion { get; set; }
        ModelType ModelType { get; }
        IValueInfo<CommunicationProfile> CommProfile { get; }
        int[] BaudRates { get; set; }
        StopBits StopBits { get; set; }
        Handshake Handshake { get; set; }
        bool KeepConnectionOpened { get; }
        bool KeepPhysicalLayerOpened { get; }
        bool SkipReleaseAssociation { get; }
        bool KeepZveiAlive { get; }
        int ZveiAliveIntervalMsecs { get; }
        List<ModelParam> ModelParams();
        List<UIModelParamInfo> SupportedUIModelParams();
        List<SequenceModelParam> SupportedSequenceModelParams();
        List<DeviceActivityCauses> SupportedActivityCauses();
        List<CcaCiaAssociations> CcaCiaAssociations();

        List<Calibro> Calibri();

        bool Supports(ModelParam mp);
        bool Supports(UIModelParam uiMP);
        bool Supports(UIModelParam uiMP, ModelParamMode mode);
        bool Supports(SequenceModelParam seqMP);
        bool Supports(DeviceOperationType operationType);
        bool Supports(DeviceActivityCauses activityCause);
        DeviceOperationMap OperationMap { get; }
        void Attach(DeviceOperationMap operationMap);
        int MetrologicalLogBookProfileEntriesMaxCount { get; }
        int MetrologicalLogBookProfileMaxBufferLength { get; }
        int EventLogBookProfileEntriesMaxCount { get; }
        int EventLogBookProfileMaxBufferLength { get; }
        int DailyLoadProfileEntriesMaxCount { get; }
        int DailyLoadProfileMaxBufferLength { get; }
        int PM1LogBookProfileMaxBufferLength { get; }
        string ManufacturerID { get; set; }
        string User0 { get; }
        byte[] User0Password { get; }
        string KeyGarante { get; }
        string KeyC { get; }
        string KeyT { get; }
        List<string> DeviceModules { get; }
        List<string> Manufacturers { get; }
        string Type { get; }
        string Version { get; }
        string MajorVersion { get; set; }
        string MinorVersion { get; set; }
        int? WakeUpDurationMinutes { get; }
        int WakeUpDurationMinutesOrDefault { get; }
        int CommunicationTestAfterWritingDelaySeconds { get; }
        int? LeakageTestMinDurationSec { get; }
        int? LeakageTestMaxDurationSec { get; }
        int? LeakageTestMinFlowLh { get; }
        int? LeakageTestMaxFlowLh { get; }

        Manufacturer ManufacturerDescription { get; }
        int? VolumeFractionDigits { get; }
        int? VolumeIntegerDigits { get; }

        bool SupportVersioning { get; }

        DeviceService Service { get; }
    }
}