using System.Collections;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General
{
    public class ModemDiagnosticsForItronRF1sVGAttribute : DLMSAttribute<CurrentDiagnosticsFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_MODEM };

        public ModemDiagnosticsForItronRF1sVGAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 5, 2, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ModemDiagnosticsForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray baValue = (BitArray)value;

            var flags = new CurrentDiagnosticsFlags();

            flags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, baValue.Get(0));
            flags.SetFlag(CurrentDiagnosticsValue.NoExternalPower, baValue.Get(1));
            flags.SetFlag(CurrentDiagnosticsValue.SocketOpeningError, baValue.Get(2));
            flags.SetFlag(CurrentDiagnosticsValue.SIMCardLock, baValue.Get(5));
            flags.SetFlag(CurrentDiagnosticsValue.IncorrectPIN, baValue.Get(7));
            flags.SetFlag(CurrentDiagnosticsValue.NetworkNotFound, baValue.Get(14));
            flags.SetFlag(CurrentDiagnosticsValue.ModemClockSynchronizationFailed, baValue.Get(15));
            flags.SetFlag(CurrentDiagnosticsValue.EventLogComplete, baValue.Get(18));
            flags.SetFlag(CurrentDiagnosticsValue.EventLogEqualOrMoreThan90Percent, baValue.Get(19));
            flags.SetFlag(CurrentDiagnosticsValue.FCFWCRCError, baValue.Get(24));
            flags.SetFlag(CurrentDiagnosticsValue.FCParametersCRCError, baValue.Get(25));
            flags.SetFlag(CurrentDiagnosticsValue.ParamLogFull, baValue.Get(26));
            flags.SetFlag(CurrentDiagnosticsValue.ParamLog90Percent, baValue.Get(27));
            flags.SetFlag(CurrentDiagnosticsValue.DatabaseCorrupt, baValue.Get(28));
            flags.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, baValue.Get(30));
            flags.SetFlag(CurrentDiagnosticsValue.IncorrectRemoteIP, baValue.Get(32));
            flags.SetFlag(CurrentDiagnosticsValue.GSMGPRSRegistrationFailure, baValue.Get(33));
            flags.SetFlag(CurrentDiagnosticsValue.IncorrectRemotePort, baValue.Get(34));
            flags.SetFlag(CurrentDiagnosticsValue.NoRegistration, baValue.Get(35));
            flags.SetFlag(CurrentDiagnosticsValue.SIMCardError, baValue.Get(36));
            flags.SetFlag(CurrentDiagnosticsValue.IncorrectPassword, baValue.Get(40));
            flags.SetFlag(CurrentDiagnosticsValue.CCMBTimeSyncError, baValue.Get(41));
            flags.SetFlag(CurrentDiagnosticsValue.AccessRightsSyncError, baValue.Get(42));
            flags.SetFlag(CurrentDiagnosticsValue.PasswordSyncError, baValue.Get(43));
            flags.SetFlag(CurrentDiagnosticsValue.OtherNetworkFailures, baValue.Get(45));
            flags.SetFlag(CurrentDiagnosticsValue.NetworkNoConnection, baValue.Get(47));
            flags.SetFlag(CurrentDiagnosticsValue.BlinkaAuthenticationFailure, baValue.Get(56));
            flags.SetFlag(CurrentDiagnosticsValue.BlinkaError, baValue.Get(57));
            flags.SetFlag(CurrentDiagnosticsValue.ExternalMemoryError, baValue.Get(61));
            flags.SetFlag(CurrentDiagnosticsValue.SelfCheckWDT, baValue.Get(62));
            flags.SetFlag(CurrentDiagnosticsValue.StackError, baValue.Get(63));

            SetValue(flags);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ModemCurrentDiagnostics.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ModemCurrentDiagnostics.Invalidate(exInvalidate);
        }

        public override CurrentDiagnosticsFlags Value { get; protected set; }
    }
}