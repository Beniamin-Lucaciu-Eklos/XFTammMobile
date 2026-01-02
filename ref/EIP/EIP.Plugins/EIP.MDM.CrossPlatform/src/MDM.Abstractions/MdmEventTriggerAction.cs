using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public static class MdmEventTriggerAction
    {
        public const string ResourcePrefix = "MdmEventTriggerAction";

        // MDM Internal
        public const string MdmPrefix = "MDM";
        public const string DailyDeviceCommunication = "MDMDLYCOMCAL";
        public const string HesConfiguration = "MDMDEVHESCFG";
        public const string AlarmDeviceInstallation = "MDMALMDEVINS";
        public const string AlarmDeviceRemoval = "MDMALMDEVREM";

        // Terranova Hes
        public const string TrnPrefix = "TRN";
        public const string TrnMasterfilesDeviceCreate = "TRNHDEVCRE";
        public const string TrnMasterfilesDeviceInstallation = "TRNHDEVINS";
        public const string TrnMasterfilesDeviceUpdate = "TRNHDEVUPD";
        public const string TrnMasterfilesDeviceRemove = "TRNHDEVREM";
        public const string TrnMasterfilesDeviceSubstitute = "TRNHDEVSUB";
        public const string TrnHesProtocolCodesUpdate = "TRNHPRTCFG";

        // ENEL Hes
        public const string EnelPrefix = "ENLH";
        public const string EnelMasterfileDeviceCreate = "ENLHMFDEVCRE";
        public const string EnelMasterfileDeviceUpdate = "ENLHMFDEVUPD";
        public const string EnelMasterfileDeviceDelete = "ENLHMFDEVDEL";
        public const string EnelMasterfileSupplyPointDeviceInstallation = "ENLHSUDEVINS";
        public const string EnelMasterfileSupplyPointDeviceUpdate = "ENLHSUDEVUPD";
        public const string EnelMasterfileSupplyPointDeviceRemove = "ENLHSUDEVREM";
        public const string EnelMasterfileSupplyPointDeviceSubstitute = "ENLHSUDEVSUB";

        // Generic Hes
        public const string ExtPrefix = "EXTH";
        public const string ExtMasterfileSupplyPointCreate = "EXTHMFSUPCRE";
        public const string ExtMasterfileSupplyPointUpdate = "EXTHMFSUPUPD";
        public const string ExtMasterfileSupplyPointDelete = "EXTHMFSUPDEL";
        public const string ExtMasterfileWorkforceOperatorCreate = "EXTHMFWOPCRE";
        public const string ExtMasterfileWorkforceOperatorUpdate = "EXTHMFWOPUPD";
        public const string ExtMasterfileWorkforceOperatorDelete = "EXTHMFWOPDEL";
        public const string ExtMasterfileWorkforceOperationalUnitCreate = "EXTHMFWOUCRE";
        public const string ExtMasterfileWorkforceOperationalUnitUpdate = "EXTHMFWOUUPD";
        public const string ExtMasterfileWorkforceOperationalUnitDelete = "EXTHMFWOUDEL";

        public static readonly List<string> KnownEventTriggerActions = new List<string>()
        {
            DailyDeviceCommunication,
            HesConfiguration,
            AlarmDeviceInstallation,
            AlarmDeviceRemoval,
            TrnMasterfilesDeviceCreate,
            TrnMasterfilesDeviceInstallation,
            TrnMasterfilesDeviceUpdate,
            TrnMasterfilesDeviceRemove,
            TrnMasterfilesDeviceSubstitute,
            TrnHesProtocolCodesUpdate,
            EnelMasterfileDeviceCreate,
            EnelMasterfileDeviceUpdate,
            EnelMasterfileDeviceDelete,
            EnelMasterfileSupplyPointDeviceInstallation,
            EnelMasterfileSupplyPointDeviceUpdate,
            EnelMasterfileSupplyPointDeviceRemove,
            EnelMasterfileSupplyPointDeviceSubstitute,
            ExtMasterfileSupplyPointCreate,
            ExtMasterfileSupplyPointUpdate,
            ExtMasterfileSupplyPointDelete,
            ExtMasterfileWorkforceOperatorCreate,
            ExtMasterfileWorkforceOperatorUpdate,
            ExtMasterfileWorkforceOperatorDelete,
            ExtMasterfileWorkforceOperationalUnitCreate,
            ExtMasterfileWorkforceOperationalUnitUpdate,
            ExtMasterfileWorkforceOperationalUnitDelete
        };
    }

    public static class MdmEventTriggerActionExtensions
    {
        public static string GetEventTriggerActionResource(this string eventTriggerAction, ITrnResourcesService manager, CultureInfo culture)
        {
            string eventTriggerActionResource = manager.GetConstantResource(MdmEventTriggerAction.ResourcePrefix, eventTriggerAction, culture);
            return eventTriggerActionResource;
        }
    }
}
