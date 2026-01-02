using TammMobile.Comm.Modbus.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.Modbus.Layers
{
    public class ModbusSettings : LayerSettings
    {
        public const uint DefaultMaxPDU = 256;

        public ModbusSettings(ITMDeviceIdentity identity, Tsm.ModBus.ModBusMode modbusMode,
                                int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings,
                                string key, ModbusSlave slave,
                                Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : this(identity, modbusMode, timeout, connectionRetries, physicalSettings, DefaultMaxPDU, key, slave,
                    keepConnectionOpened, keepPhysicalLayerOpened)
        {
        }

        public ModbusSettings(ITMDeviceIdentity identity, Tsm.ModBus.ModBusMode modbusMode,
                                int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings, uint maxPDU,
                                string key, ModbusSlave slave,
                                Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : base(timeout, connectionRetries, physicalSettings, keepConnectionOpened, keepPhysicalLayerOpened)
        {
            Identity = identity;
            ModbusMode = modbusMode;
            MaxPDU = maxPDU;
            Key = key;
            Slave = slave;
        }

        public ITMDeviceIdentity Identity { get; protected set; }

        public Tsm.ModBus.ModBusMode ModbusMode { get; set; }

        public uint MaxPDU { get; protected set; }

        public string Key { get; set; }

        public ModbusSlave Slave { get; set; }

        public uint LocalFrameCounter { get; set; }

        public override ModbusSettings ShallowCopy<ModbusSettings>()
        {
            ModbusSettings shallowCopy = (ModbusSettings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}