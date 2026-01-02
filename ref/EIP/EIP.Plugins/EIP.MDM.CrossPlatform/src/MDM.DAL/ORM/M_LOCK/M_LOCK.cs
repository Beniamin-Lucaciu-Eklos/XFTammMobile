using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_LOCK
{
    [ExcludeFromCodeCoverage]
    public static class M_LOCKConstants
    {
        public const string DeviceDataMark = "EDEDPTAG";
        public const string CommissioningMark = "MNTFECOM";
        public const string _2GEnablingMark = "MNTFE2GE";
        public const string QuarterHourLoadProfilesToRetiEnergiaMark = "MILPQTX";
        public const string WorkOrderCommandsForHesMark = "MPROCDHES";
        public const string WorkForceOrderCommandsForHesMark = "MCMDWHES";
        public const string StandAloneCommandsForHesMark = "MCMDSHES";
        public const string LoadProfileCutOffEvaluation = "MILPQCO";
        public const string MSE_M_MSEEX_Synchronization = "MSEEXSYNC";
        public const string MMU_M_MMUEX_Synchronization = "MMUEXSYNC";
        public const string UTE_M_UTEEX_Synchronization = "UTEEXSYNC";
        public const string FORN_M_FORNEX_Synchronization = "FORNEXSYNC";
        public const string W8UO_M_W8UOEX_Synchronization = "W8UOEXSYNC";
        public const string WorkOrderAdditionalCommandsForHesMark = "MPROCDADDH";
        public const string DailyAlarmProcessing = "ALMDLYPROC";
    }
}