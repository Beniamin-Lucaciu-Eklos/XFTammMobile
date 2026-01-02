using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace TammMobile.Comm.Enel.SMPR
{
    public static class SMPRConstants
    {
        public const string DefaultEnelSmartModulePackageName = "wfm.in.enel.com.dpr";
        public const string DefaultEnelSmartModuleIntentAction = "wfm.in.enel.com.dpr.COMMAND";

        public const string InstallationCommand = "INS";
        public const string CurrentPeriodReadingCommand = "LPC";
        public const string AccountTransferCommand = "VOL";
        public const string PreviousPeriodReadingCommand = "LPP";
        public const string SupplyActivationCommand = "ATT";
        public const string SupplyActivationPostArrearageCommand = "APM";
        public const string SupplyDisconnectionCommand = "DIS";
        public const string SupplyDisconnectionForArrearageCommand = "DPM";
        public const string ReprogrammingCommand = "RIP";
        public const string TariffReprogrammingCommand = "RCT";
        public const string DeviceDisplayReprogrammingCommand = "RCD";
        public const string DeviceLanguageReprogrammingCommand = "RCL";
        public const string ContractDataVariationsCommand = "VDC";
        public const string SupplyReductionForArrearageCommand = "RPM";
        public const string RemovalCommand = "RIM";
        public const string DiagnosticsResetCommand = "SPO";

        public const int MaxAnnualTariffItems = 6;
        public static readonly IEnumerable<DateTime> DefaultAnnualTariffItems = new List<DateTime> { new DateTime(2000, 12, 31) };
        public static readonly TimeSpan DefaultTariffMidnight = new TimeSpan(0, 0, 0);

        public const int DefaultWeekTariffConfigurationsCount = 8;

        public static readonly IReadOnlyList<MdmDeviceLanguage> AllowedLanguages = new List<MdmDeviceLanguage>
        {
            MdmDeviceLanguage.de_DE, MdmDeviceLanguage.it_IT
        };
    }
}
