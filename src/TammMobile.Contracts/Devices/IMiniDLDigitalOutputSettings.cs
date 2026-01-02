using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public interface IMiniDLDigitalOutputSettings
    {
        IDeviceValue<MiniDLDigitalOutputMode> Mode { get; }

        IDeviceValue<MiniDLDigitalOutputPrescaler> Prescaler { get; }

        IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> VolumeIdentifier { get; }

        IDeviceValue<MiniDLDigitalOutputCommandState> CommandState { get; }

        IDeviceValue<ushort> CommandLength { get; }

        IDeviceValue<ushort> CommandPeriod { get; }

        IDeviceValue<CurrentDiagnosticsFlags> DiagnosticsFlags { get; }
    }
}
