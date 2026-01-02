using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Comm
{
    public interface ISerialPortInfo
    {
        string DeviceID { get; }
        string PnpDeviceID { get; }
        string HardwareName { get; }
        string Description { get; }
        string OwnerDeviceAddress { get; }
        string OwnerDeviceName { get; }
        bool IsBluetooth { get; }
        bool IsBluetoothOutgoingPort { get; }
        bool IsUSB { get; }
        void UpdateInfo(string hardwareName, string pnpDeviceID);
        void UpdateInfo(string ownerDeviceName);
    }
}
