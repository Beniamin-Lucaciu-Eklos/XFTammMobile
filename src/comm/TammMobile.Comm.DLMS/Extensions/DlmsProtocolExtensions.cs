using System;
using System.Collections.Generic;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms
{
    public static class DlmsProtocolExtensions
    {
        public static DeviceAssociationKind GetDlmsDefaultAssociationKind(this ProtocolVersion version)
        {
            switch (version)
            {
                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS:
                case ProtocolVersion.DLMS_UNITS_MG_SICONIA:
                case ProtocolVersion.DLMS_UNITS_MG_METERSIT:
                case ProtocolVersion.DLMS_UNITS_MG_WATERTECH:
                case ProtocolVersion.DLMS_UNITS_MG_ZENNER:
                case ProtocolVersion.DLMS_UNITS_MG_AEM:
                case ProtocolVersion.DLMS_LLSCP_ITRON_GALLUS_NET:
                    return DeviceAssociationKind.Management;

                case ProtocolVersion.DLMS_LLSCP_LANDISGYR:
                    return DeviceAssociationKind.Broadcasting;
                case ProtocolVersion.DLMS_LLSCP_ISKRA:
                    return DeviceAssociationKind.ManagementLls;

                case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                    return DeviceAssociationKind.InstallerMaintainer;

                default:
                    return DeviceAssociationKind.InstallerMaintainer;
            };
        }

        public static DeviceAssociationKind GetDlmsFirmwareUpdateAssociationKind(this IDeviceActivity activity)
        {
            return activity.ValuesForWriting.FirmwareUpdateModality.Value;
        }

        public static IEnumerable<byte> GetDlmsKeyForFirmwareUpdate(this IDeviceActivity activity)
        {
            DeviceAssociationKind associationKind = activity.GetDlmsFirmwareUpdateAssociationKind();

            IEnumerable<byte> key = associationKind switch
            {
                DeviceAssociationKind.ManagementForFirmwareUpdate => activity.ValuesForWriting.FirmwareKeyC.Value,

                DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate => activity.Device.Keys.KeyT.ParseHexStringAsByteArray(),

                _ => throw new NotImplementedException($"{associationKind}")
            };

            return key;
        }

        public static string GetDlmsKey(this IDeviceSecurityKeys keys, DeviceAssociationKind associationKind, ProtocolVersion protocolVersion)
        {
            string key = associationKind switch
            {
                DeviceAssociationKind.InstallerMaintainer when protocolVersion == ProtocolVersion.DLMS_LLSCP_ACTARIS => keys.User0Password,

                DeviceAssociationKind.InstallerMaintainer
                or DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate => keys.KeyT,

                DeviceAssociationKind.Management
                or DeviceAssociationKind.ManagementForFirmwareUpdate => keys.KeyC,

                DeviceAssociationKind.ManagementLls => keys.User0Password,

                DeviceAssociationKind.Broadcasting when protocolVersion == ProtocolVersion.DLMS_LLSCP_LANDISGYR => keys.User0Password,

                _ => null
            };

            return key;
        }

        public static string GetPlmnQualityDescription(this uint plmn)
        {
            string plmnQualityDescription = string.Empty;

            if (plmn == 0)
                plmnQualityDescription = "Lettura automatica dalla SIM"; // CommResources.SignalLess113;
            else if (20201 < plmn && plmn < 732123)
                plmnQualityDescription = "Impostazione dall'utente";
            return plmnQualityDescription;
        }
    }
}