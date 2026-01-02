using DBEnum;
using System;

namespace TammMobile.Core.Devices.Values
{
    [Flags]
    public enum DLMSIMSetupPermissionFlags
    {
        SetsAndActionsEnabled = 0x1,
        MetrologicalEventLogResetEnabled = 0x2,
        MetrologicalRelevantItemsChangesEnabled = 0x4,
        ValveManagementEnabled = 0x8,
        BatteryChangeEnabled = 0x10,
        ClockSynchronizationEnabled = 0x20,
        DatabaseResetEnabled = 0x40,
        PM1SetsAndActionsEnabled = 0x80,
    }

    public class DLMSIMSetupInfo
    {
        public DLMSIMSetupPermissionFlags Permission { get; set; }
        public uint ScheduledTime { get; set; }
        public ushort PresetDuration { get; set; }

        public bool IsSetsAndActionsEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.SetsAndActionsEnabled); } }
        public bool IsMetrologicalEventLogResetEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.MetrologicalEventLogResetEnabled); } }
        public bool IsMetrologicalRelevantItemsChangesEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.MetrologicalRelevantItemsChangesEnabled); } }
        public bool IsValveManagementEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.ValveManagementEnabled); } }
        public bool IsBatteryChangeEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.BatteryChangeEnabled); } }
        public bool IsClockSynchronizationEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.ClockSynchronizationEnabled); } }
        public bool IsDatabaseResetEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.DatabaseResetEnabled); } }
        public bool IsPM1SetsAndActionsEnabled { get { return this.Permission.HasFlag(DLMSIMSetupPermissionFlags.PM1SetsAndActionsEnabled); } }
    }
}
