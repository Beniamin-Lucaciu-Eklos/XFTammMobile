using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xDEDx;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData
{
    public static class DeviceRawDataV1MappingHelper
    {
        public const string CustomCodePrefix = "C_";

        private static readonly Dictionary<MdmDeviceRawDataKind, DeviceDataDefaults> DeviceRawDataKindMap = new Dictionary<MdmDeviceRawDataKind, DeviceDataDefaults>()
        {
            { MdmDeviceRawDataKind.SupplyPointCode, DeviceDataDefaults.Build(MdmDeviceDataCode.SupplyPointCode, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.EndOfDay, DeviceDataDefaults.Build(MdmDeviceDataCode.EndOfDay, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.GprsApn, DeviceDataDefaults.Build(MdmDeviceDataCode.GprsApn, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.PhoneNumber, DeviceDataDefaults.Build(MdmDeviceDataCode.PhoneNumber, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.PrimayHesReference, DeviceDataDefaults.Build(MdmDeviceDataCode.PrimayHesReference, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.SecondaryHesReference, DeviceDataDefaults.Build(MdmDeviceDataCode.SecondaryHesReference, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.FirmwareVersion, DeviceDataDefaults.Build(MdmDeviceDataCode.FirmwareVersion, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceInfo, null) },
            { MdmDeviceRawDataKind.AutomaticWakeUp, DeviceDataDefaults.Build(MdmDeviceDataCode.AutomaticWakeUp, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.RadioSignalStrength, DeviceDataDefaults.Build(MdmDeviceDataCode.RadioSignalStrength, MdmDeviceDataStorageKind.History, MdmDeviceDataCategory.CommunicationInfo, MdmDeviceDataUnitOfMeasurementCode.RadioSignalStrength) },
            { MdmDeviceRawDataKind.RadioChannel, DeviceDataDefaults.Build(MdmDeviceDataCode.RadioChannel, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.PushSetup, DeviceDataDefaults.Build(MdmDeviceDataCode.PushSetup, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.GasParameters, DeviceDataDefaults.Build(MdmDeviceDataCode.GasParameters, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.ModemConfiguration, DeviceDataDefaults.Build(MdmDeviceDataCode.ModemConfiguration, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.ValveConfiguration, DeviceDataDefaults.Build(MdmDeviceDataCode.ValveConfiguration, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceConfiguration, null) },
            { MdmDeviceRawDataKind.BatteryStatus, DeviceDataDefaults.Build(MdmDeviceDataCode.BatteryStatus, MdmDeviceDataStorageKind.History, MdmDeviceDataCategory.DeviceInfo, MdmDeviceDataUnitOfMeasurementCode.BatteryStatus) },
            { MdmDeviceRawDataKind.Diagnostics, DeviceDataDefaults.Build(MdmDeviceDataCode.Diagnostics, MdmDeviceDataStorageKind.History, MdmDeviceDataCategory.DeviceDiagnostics, null) },
            { MdmDeviceRawDataKind.FirmwareUpdateStatus, DeviceDataDefaults.Build(MdmDeviceDataCode.FirmwareUpdateStatus, MdmDeviceDataStorageKind.History, MdmDeviceDataCategory.CommunicationInfo, MdmDeviceDataUnitOfMeasurementCode.FirmwareUpdateStatus) },
            { MdmDeviceRawDataKind.ClockMisalignment, DeviceDataDefaults.Build(MdmDeviceDataCode.ClockMisalignment, MdmDeviceDataStorageKind.History, MdmDeviceDataCategory.DeviceInfo, MdmDeviceDataUnitOfMeasurementCode.ClockMisalignment) },
            { MdmDeviceRawDataKind.InstallationStatus, DeviceDataDefaults.Build(MdmDeviceDataCode.InstallationStatus, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.OtherInfo, null) },
            { MdmDeviceRawDataKind.ReachabilityStatus, DeviceDataDefaults.Build(MdmDeviceDataCode.ReachabilityStatus, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceDiagnostics, null) },
            { MdmDeviceRawDataKind.ValveState, DeviceDataDefaults.Build(MdmDeviceDataCode.ValveState, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.DeviceInfo, null) },
            { MdmDeviceRawDataKind.TariffConfiguration, DeviceDataDefaults.Build(MdmDeviceDataCode.TariffConfiguration, MdmDeviceDataStorageKind.Changes, MdmDeviceDataCategory.MeasureConfiguration, null) },
        };

        internal static M_IDEDP MapInternalQuarterDeviceRawDataV1(M_EDED_ImportProcessing item, IMdmContext context)
        {
            M_IDEDP deviceData = new M_IDEDP()
            {
                FST = MdmInternalDeviceDataStatus.New,
                IDN = item.IDN,
                KSE = item.KSE,
                CODE = item.CODE,
                DTA = item.DTA,
                DTE = item.DTE,
                TSTORE = item.TSTORE,
                DTC = item.DTC,
                RSRC = item.RSRC,
                TSRC = item.TSRC,
                CAT = item.CAT,
                VAL = item.VAL,
                UOM = item.UOM,
                PTAG = null,
                UCD = DateTime.Now
            };

            return deviceData;
        }

        internal static M_EDEDR MapInternalRejectedDeviceRawDataV1(M_EDED_ImportProcessing item, IMdmContext context)
        {
            M_EDEDR deviceData = new M_EDEDR()
            {
                CODE = item.CODE,
                CODMSE = item.CODMSE,
                IDTLT = item.IDTLT,
                DTA = item.DTA,
                DTE = item.DTE,
                TSTORE = item.TSTORE,
                DTC = item.DTC,
                RSRC = item.RSRC,
                TSRC = item.TSRC,
                CAT = item.CAT,
                VAL = item.VAL,
                UOM = item.UOM,
                UCD = DateTime.Now
            };

            return deviceData;
        }

        public static DeviceDataDefaults MapDeviceRawDataKindToDeviceDataDefaults(MdmDeviceRawDataKind kind)
        {
            var deviceDataDefaults = DeviceRawDataKindMap.ContainsKey(kind) ? DeviceRawDataKindMap[kind] : new DeviceDataDefaults();
            return deviceDataDefaults;
        }

        public static MdmDeviceRawDataKind MapDeviceDataCodeToDeviceRawDataKind(string deviceDataCode)
        {
            if (deviceDataCode.IsNullOrWhiteSpace() || deviceDataCode.StartsWith(CustomCodePrefix))
                return MdmDeviceRawDataKind.Custom;

            var kvpMdmDeviceRawDataKindItems = DeviceRawDataKindMap.Where(x => x.Value.Code == deviceDataCode);
            return kvpMdmDeviceRawDataKindItems?.Count() > 0 ? kvpMdmDeviceRawDataKindItems.First().Key : MdmDeviceRawDataKind.Custom;
        }

        public static MdmExternalDataSource MapExternalSoftwareToExternalDataSource(MdmExternalSoftware software)
        {
            switch (software)
            {
                case MdmExternalSoftware.EnelTwoBeatHes:
                case MdmExternalSoftware.TerranovaHes:
                case MdmExternalSoftware.StandardIntegrationHes:
                    return MdmExternalDataSource.Hes;

                case MdmExternalSoftware.TammMobile:
                    return MdmExternalDataSource.Mobile;

                default:
                    return MdmExternalDataSource.Hes;
            }
        }

        //TODO: SPOSTARE I MAPPING IN TAMM SHARED LIBRARY
        public static string MapRawValueToMdmValue(string rawValue, MdmDeviceRawDataKind kind, MdmExternalSoftware software)
        {
            string value = rawValue;

            if (kind != MdmDeviceRawDataKind.Custom)
            {
                switch (kind)
                {
                    case MdmDeviceRawDataKind.ReachabilityStatus:
                        {
                            if (software == MdmExternalSoftware.EnelTwoBeatHes)
                                value = EnelTwoBeatDeviceRawDataV1MappingHelper.MapReachabilityStatusToMdmValue(rawValue);
                        }
                        break;

                    case MdmDeviceRawDataKind.InstallationStatus:
                        {
                            if (software == MdmExternalSoftware.EnelTwoBeatHes)
                                value = EnelTwoBeatDeviceRawDataV1MappingHelper.MapInstallationStatusToMdmValue(rawValue);
                        }
                        break;

                    default:
                        value = rawValue;
                        break;
                }
            }

            return value;
        }

        public static M_EDED MapDeviceRawDataV1(InternalDeviceRawDataV1 deviceData, ITrnContext context)
        {
            string value = null;

            try
            {
                value = MapRawValueToMdmValue(deviceData.RawValue, deviceData.Kind.Value, deviceData.Source);
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                //intentionally not re-throw (using raw value)
                value = deviceData.RawValue;
            }

            var eded = new M_EDED()
            {
                CODMSE = deviceData.DeviceSerialNumber,
                IDTLT = deviceData.RemoteReadingId,
                DTA = deviceData.AcquisitionDate ?? DateTime.MinValue,
                DTC = deviceData.DeviceCommunicationDate,
                DTE = deviceData.ReceivingDate,
                VAL = value,
                RSRC = MapExternalSoftwareToExternalDataSource(deviceData.Source),
                TSRC = deviceData.DataSourceKind
            };

            if (deviceData.Kind.Value == MdmDeviceRawDataKind.Custom)
            {
                eded.CAT = deviceData.CustomInfo.Category.Value;
                eded.CODE = deviceData.CustomInfo.Code;
                eded.TSTORE = deviceData.CustomInfo.StorageKind.Value;
                eded.UOM = deviceData.CustomInfo.UnitOfMeasurement;
            }
            else
            {
                DeviceDataDefaults dataDefaults = MapDeviceRawDataKindToDeviceDataDefaults(deviceData.Kind.Value);

                eded.CAT = dataDefaults.Category;
                eded.CODE = dataDefaults.Code;
                eded.TSTORE = dataDefaults.StorageKind;
                eded.UOM = deviceData.CustomInfo?.UnitOfMeasurement ?? dataDefaults.UnitOfMeasurement;
            }

            return eded;
        }

        public static string BuildRawReachabilityOrInstallationStatusInfoValue(string rawStatus, DateTime? timestamp, string lineOfCommunication, string invertedPhaseFlag, string sourceOfCommissioning)
        {
            return string.Join(TrnSeparators.PropertiesSeparator, rawStatus, (timestamp ?? DateTime.Now).PackDateTimeyyyyMMddHHmmss(), lineOfCommunication.IfNullOrWhiteSpace(() => string.Empty), invertedPhaseFlag.IfNullOrWhiteSpace(() => string.Empty), sourceOfCommissioning.IfNullOrWhiteSpace(() => string.Empty));
        }

        public static string ExtractRawReachabilityOrInstallationStatusValueFromRawInfo(string rawInfo)
        {
            string rawStatusValue = ExtractStringParameterRawInfo(rawInfo, 0);

            return rawStatusValue;
        }

        public static DateTime? ExtractReachabilityOrInstallationTimestampFromRawInfo(string rawInfo)
        {
            DateTime? timestamp = null;

            if (!rawInfo.IsNullOrEmpty())
            {
                var rawValues = rawInfo.SafeSplit(TrnSeparators.PropertiesSeparator);
                if (rawValues != null && rawValues.Length > 1)
                    timestamp = rawValues[1].TryUnPackDateTimeyyyyMMddHHmmss();
            }

            return timestamp;
        }

        public static string ExtractLineOfCommunicationFromRawInfo(string rawInfo)
        {
            string lineOfCommunication = ExtractStringParameterRawInfo(rawInfo, 2);

            return lineOfCommunication;
        }

        public static SourceOfCommunicationEnum? ExtractSourceOfCommissioningFromRawInfo(string rawInfo)
        {
            SourceOfCommunicationEnum? result = null;

            string rawSource = ExtractStringParameterRawInfo(rawInfo, 4);
            if (!rawSource.IsNullOrEmpty())
            {
                if (rawSource == SourceOfCommunicationEnum.PLC.GetDbValue())
                {
                    result = SourceOfCommunicationEnum.PLC;

                }
                else if (rawSource == SourceOfCommunicationEnum.RF.GetDbValue())
                {
                    result = SourceOfCommunicationEnum.RF;
                }
            }

            return result;
        }

        public static string BuildRawTariffConfigurationInfoValue(IWeekTariffConfigurationV1 configuration, ITrnContext context)
        {
            return configuration?.SerializeAsJson(context);
        }

        private static string ExtractStringParameterRawInfo(string rawInfo, int index)
        {
            string result = null;

            if (!rawInfo.IsNullOrEmpty())
            {
                var rawValues = rawInfo.SafeSplit(TrnSeparators.PropertiesSeparator);
                if (index >= 0 && rawValues != null && rawValues.Length > index)
                    result = rawValues[index];
            }

            return result;
        }
    }
}
